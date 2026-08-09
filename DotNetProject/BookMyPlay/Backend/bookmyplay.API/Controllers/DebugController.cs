using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookMyPlay.API.Data;

namespace bookmyplay.API.Controllers
{
    [ApiController]
    [Route("api/debug")]
    public class DebugController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DebugController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("schema")]
        public async Task<IActionResult> GetSchema()
        {
            var results = new List<object>();
            try
            {
                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = @"
                        SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_KEY, EXTRA, COLUMN_DEFAULT
                        FROM information_schema.columns 
                        WHERE table_schema = 'bookmyplay' 
                          AND table_name IN ('audit_logs', 'password_reset_tokens', 'support_tickets', 'website_settings')
                        ORDER BY TABLE_NAME, ORDINAL_POSITION;";
                    
                    _context.Database.OpenConnection();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            results.Add(new
                            {
                                TableName = reader.GetString(0),
                                ColumnName = reader.GetString(1),
                                DataType = reader.GetString(2),
                                IsNullable = reader.GetString(3),
                                ColumnKey = reader.GetString(4),
                                Extra = reader.GetString(5),
                                ColumnDefault = reader.IsDBNull(6) ? null : reader.GetValue(6).ToString()
                            });
                        }
                    }
                }
                return Ok(results);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
