using EmployeeApplication.Data;
using EmployeeApplication.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        //private readonly EmployeeDetails _obj;
        public EmployeeController(EmployeeDbContext context)//, EmployeeDetails obj
        {
            _context = context;
            //_obj = obj;
        }
        [HttpGet]
        public async Task<IActionResult> getEmployees()
        {
            var employees = await _context.EmpInfos.ToListAsync();
            var emppass = await _context.EmpPassportInfos.ToListAsync();
            List<EmployeeDetails> employeeDetails = new List<EmployeeDetails>();
            
            foreach (var employee in employees)
            {
                var emppassport=emppass.FirstOrDefault(x=>x.EmpId==employee.EmpId);
                if (emppassport != null)
                {
                    EmployeeDetails obj = new EmployeeDetails();
                    obj.EmpId = employee.EmpId;
                    obj.EmpName=employee.EmpName;
                    obj.EmpEmail = employee.EmpEmail;
                    obj.PassportId = emppassport.PassportId;
                    obj.PassportNo=emppassport.PassportNo;
                    obj.ExpDate=emppassport.ExpDate;
                    employeeDetails.Add(obj);
                }
            }
            return Ok(employeeDetails);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getEmployee(int id)
        {
            var employee = await _context.EmpInfos.FindAsync(id);
            if (employee==null)
            {
                return NotFound("employee not found");
            }
            var emppass = await _context.EmpPassportInfos.FirstOrDefaultAsync(p=>p.EmpId==id);
            if (emppass == null)
            {
                return NotFound("employee not found");
            }
            EmployeeDetails obj = new EmployeeDetails();
            obj.EmpId = employee.EmpId;
            obj.EmpName = employee.EmpName;
            obj.EmpEmail = employee.EmpEmail;
            obj.PassportId = emppass.PassportId;
            obj.PassportNo = emppass.PassportNo;
            obj.ExpDate = emppass.ExpDate;                    
              
            return Ok(obj);
        }

        [HttpPost]
        public async Task<IActionResult> createEmployee(EmployeeDetails employeeDetails)
        {
            EmpInfo emp =new EmpInfo()
            {
                EmpEmail = employeeDetails.EmpEmail,
                EmpName = employeeDetails.EmpName
            };
            _context.EmpInfos.Add(emp);
            await _context.SaveChangesAsync();

            EmpPassportInfo emppass = new EmpPassportInfo()
            {
                PassportNo = employeeDetails.PassportNo,
                ExpDate = employeeDetails.ExpDate,
                EmpId = emp.EmpId,
            };
            _context.EmpPassportInfos.Add(emppass);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message="record added successfully",
                EmployeeId = emp.EmpId,
                EmployeeDetails =employeeDetails
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> updateEmployee(EmployeeDetails employeeDetails,int id)
        {
            var data = await _context.EmpInfos.FindAsync(id);
            if (data == null)
            {
                return NotFound("Employee not found");
            }
            data.EmpName = employeeDetails.EmpName;
            data.EmpEmail = employeeDetails.EmpEmail;

            _context.EmpInfos.Update(data);
            await _context.SaveChangesAsync();

            var passport = await _context.EmpPassportInfos.FirstOrDefaultAsync(p=>p.EmpId== id);

            if (passport == null)
            {
                return NotFound("Employee not found");
            }
            passport.PassportNo = employeeDetails.PassportNo;
            passport.ExpDate = employeeDetails.ExpDate;

            _context.EmpPassportInfos.Update(passport);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Message="record updated successfully",
                EmployeeDetails = employeeDetails
            });

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> deleteEmployee(int id)
        {
            var emp= await _context.EmpInfos.FindAsync(id);
            if (emp == null)
            {
                return NotFound("employee not found");
            }
            var emppass = await _context.EmpPassportInfos.FirstOrDefaultAsync(m=>m.EmpId==id);
            if (emppass == null)
            {
                return NotFound("employee not found");
            }

            _context.EmpPassportInfos.Remove(emppass);
            await _context.SaveChangesAsync();
            _context.EmpInfos.Remove(emp);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Message = "record deleted successfully"
            });

        }
    }
}
