using Hrivanta_HR.Services.Common;
using HrivantaHR.Services.Account;
using HrivantaHR.Services.Attendance;
using HrivantaHR.Services.Department;
using HrivantaHR.Services.Designation;
using HrivantaHR.Services.Employee;
using HrivantaHR.Services.EmployeeType;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<DatabaseService>();
builder.Services.AddScoped<LoginService>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<DesignationService>();
builder.Services.AddScoped<EmployeeTypeService>();
builder.Services.AddScoped<AttendanceService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
