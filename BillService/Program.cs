using BillService.Messaging;
using BillService.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<BillingDbContext>(options => options.UseNpgsql(
    builder.Configuration.GetConnectionString("DefaultConnection") ??
    "Host=localhost;Database=BillsDB;Username=postgres;Password=admin"));
builder.Services.AddScoped<BillStore>();
builder.Services.AddHostedService<AppointmentCreatedConsumer>();
builder.Services.AddHostedService<LabTestCompletedConsumer>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BillingDbContext>();
    await db.Database.ExecuteSqlRawAsync("CREATE TABLE IF NOT EXISTS billing_invoices (\"Id\" uuid PRIMARY KEY, appointment_id uuid NOT NULL UNIQUE, patient_id uuid NOT NULL, doctor_id uuid NOT NULL, amount numeric(12,2) NOT NULL DEFAULT 0, status varchar(30) NOT NULL DEFAULT 'Pending', created_at timestamp with time zone NOT NULL DEFAULT now()); CREATE TABLE IF NOT EXISTS billing_charges (\"Id\" uuid PRIMARY KEY, bill_id uuid NOT NULL REFERENCES billing_invoices(\"Id\") ON DELETE CASCADE, source_id varchar(100) NOT NULL, description varchar(200) NOT NULL, amount numeric(12,2) NOT NULL CHECK (amount >= 0), created_at timestamp with time zone NOT NULL DEFAULT now(), CONSTRAINT uq_billing_charge_source UNIQUE (bill_id, source_id));");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
