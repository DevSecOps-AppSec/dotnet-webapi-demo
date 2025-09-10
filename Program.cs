using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Data.SqlClient;
using System;
var app = WebApplication.Create();
app.MapGet("/token", () => new Random().Next().ToString());
app.MapGet("/user", (string id) => {
  var conn = new SqlConnection("...");
  var cmd = new SqlCommand("SELECT * FROM Users WHERE Id = '" + id + "'", conn);
  return "ok";
});
app.Run();
