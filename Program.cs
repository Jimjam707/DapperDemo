using System;
using System.Data;
using System.IO;
using DapperDemo;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;

//^^^^MUST HAVE USING DIRECTIVES^^^^

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();
string connString = config.GetConnectionString("DefaultConnection");
IDbConnection conn = new MySqlConnection(connString);

#region Departments

var departmentRepo = new DapperDepartmentRepository(conn);

//departmentRepo.InsertDepartment("CSharp=61");

var departments = departmentRepo.GetDepartments();

foreach (var dep in departments)
{
    Console.WriteLine($"Name: {dep.Name} | ID: {dep.DepartmentID}");
}
#endregion Departments

var productRepo = new DapperProductRepository(conn);

var products = productRepo.GetProducts();

foreach (var prod in products)
{
    Console.WriteLine($"Name: {prod.Name} | Price: ${prod.Price} | ID: {prod.ProductID} | Category: {prod.CategoryID} | On Sale: {prod.OnSale} | Stock Level: {prod.StockLevel}");
}