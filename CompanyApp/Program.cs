using CompanyApp.Models;
using Microsoft.EntityFrameworkCore;

bool running = true;

while (running)
{

    Console.Clear();
    Console.WriteLine("Company Management System :");
    Console.WriteLine("========================================");

    Console.WriteLine("  1. Add                          ");
    Console.WriteLine("  2. Edit                         ");
    Console.WriteLine("  3. Display                      ");
    Console.WriteLine("  4. Assign Employee to Project   ");
    Console.WriteLine("  5. Delete                       ");
    Console.WriteLine("  6. Exit                         ");
    Console.Write("\nYour choice: ");

    string choice = Console.ReadLine()?.Trim() ?? "";

    switch (choice)
    {
        case "1": AddMenu(); break;
        case "2": EditMenu(); break;
        case "3": DisplayMenu(); break;
        case "4": AssignEmployeeToProject(); break;
        case "5": DeleteMenu(); break;
        case "6": running = false; break;
        default:
            Console.WriteLine("\nInvalid choice. Press any key...");
            Console.ReadKey();
            break;
    }
}

Console.WriteLine("\nGoodbye!");


//   MENUS

void AddMenu()
{
    Console.Clear();
    Console.WriteLine(" Add                    ");
    Console.WriteLine("=============================================");
    Console.WriteLine("1. Add Department               ");
    Console.WriteLine("2. Add Employee                 ");
    Console.WriteLine("3. Add Project                  ");
    Console.WriteLine("0. Back                         ");

    Console.Write("\nYour choice: ");

    string choice = Console.ReadLine()?.Trim() ?? "";
    switch (choice)
    {
        case "1": AddDepartment(); break;
        case "2": AddEmployee(); break;
        case "3": AddProject(); break;
        case "0": break;
        default:
            Console.WriteLine("\nInvalid choice. Press any key...");
            Console.ReadKey();
            break;
    }
}

void EditMenu()
{
    Console.Clear();
    Console.WriteLine(" Edit                    ");
    Console.WriteLine("=============================================");
    Console.WriteLine("1. Edit Department               ");
    Console.WriteLine("2. Edit Employee                 ");
    Console.WriteLine("3. Edit Project                  ");
    Console.WriteLine("0. Back                         ");

    string choice = Console.ReadLine()?.Trim() ?? "";
    switch (choice)
    {
        case "1": EditDepartment(); break;
        case "2": EditEmployee(); break;
        case "3": EditProject(); break;
        case "0": break;
        default:
            Console.WriteLine("\nInvalid choice. Press any key...");
            Console.ReadKey();
            break;
    }
}

void DisplayMenu()
{
    Console.Clear();
    Console.WriteLine(" Display                    ");
    Console.WriteLine("=============================================");
    Console.WriteLine("1. Display Department               ");
    Console.WriteLine("2. Display Employee                 ");
    Console.WriteLine("3. Display Project                  ");
    Console.WriteLine("0. Back                         ");

    string choice = Console.ReadLine()?.Trim() ?? "";
    switch (choice)
    {
        case "1": DisplayDepartments(); break;
        case "2": DisplayEmployees(); break;
        case "3": DisplayProjects(); break;
        case "0": break;
        default:
            Console.WriteLine("\nInvalid choice. Press any key...");
            Console.ReadKey();
            break;
    }
}


void DeleteMenu()
{
    Console.Clear();
    Console.WriteLine(" Delete                    ");
    Console.WriteLine("=============================================");
    Console.WriteLine("1. Delete Department               ");
    Console.WriteLine("2. Delete Employee                 ");
    Console.WriteLine("3. Delete Project                  ");
    Console.WriteLine("0. Back                         ");

    Console.Write("\nYour choice: ");

    string choice = Console.ReadLine()?.Trim() ?? "";
    switch (choice)
    {
        case "1": DeleteDepartment(); break;
        case "2": DeleteEmployee(); break;
        case "3": DeleteProject(); break;
        case "0": break;
        default:
            Console.WriteLine("\nInvalid choice. Press any key...");
            Console.ReadKey();
            break;
    }
}

//  ADD 


void AddDepartment()
{
    Console.Clear();
    Console.WriteLine("=== Add Department ===\n");

    Console.Write("Department Name: ");
    string name = Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrEmpty(name))
    {
        Console.WriteLine("\nName cannot be empty.");
        Console.ReadKey();
        return;
    }

    using var context = new CompanyDbContext();
    var dept = new Department { Name = name };
    context.Departments.Add(dept);
    context.SaveChanges();

    Console.WriteLine($"\n Department added! ID: {dept.DepartmentId}");
    Console.ReadKey();
}

void AddEmployee()
{
    Console.Clear();
    Console.WriteLine("=== Add Employee ===\n");

    using var context = new CompanyDbContext();
    var departments = context.Departments.AsNoTracking().ToList();

    if (!departments.Any())
    {
        Console.WriteLine("No departments found. Please add a department first.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Available Departments:");
    foreach (var d in departments)
        Console.WriteLine($"  [{d.DepartmentId}] {d.Name}");

    Console.Write("\nFirst Name: ");
    string firstName = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Last Name: ");
    string lastName = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Department ID: ");
    if (!int.TryParse(Console.ReadLine(), out int deptId) ||
        !departments.Any(d => d.DepartmentId == deptId))
    {
        Console.WriteLine("\nInvalid Department ID.");
        Console.ReadKey();
        return;
    }

    if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
    {
        Console.WriteLine("\nName fields cannot be empty.");
        Console.ReadKey();
        return;
    }

    var employee = new Employee
    {
        FirstName = firstName,
        LastName = lastName,
        DepartmentId = deptId
    };

    context.Employees.Add(employee);
    context.SaveChanges();

    Console.WriteLine($"\n Employee added! ID: {employee.EmployeeId}");
    Console.ReadKey();
}

void AddProject()
{
    Console.Clear();
    Console.WriteLine("=== Add Project ===\n");

    Console.Write("Project Name: ");
    string name = Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrEmpty(name))
    {
        Console.WriteLine("\nName cannot be empty.");
        Console.ReadKey();
        return;
    }

    Console.Write("Start Date (yyyy-MM-dd): ");
    if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly startDate))
    {
        Console.WriteLine("\nInvalid date format.");
        Console.ReadKey();
        return;
    }

    Console.Write("End Date (yyyy-MM-dd) or press Enter to skip: ");
    string endInput = Console.ReadLine()?.Trim() ?? "";
    DateOnly? endDate = null;

    if (!string.IsNullOrEmpty(endInput))
    {
        if (!DateOnly.TryParse(endInput, out DateOnly parsedEnd))
        {
            Console.WriteLine("\nInvalid date format.");
            Console.ReadKey();
            return;
        }
        endDate = parsedEnd;
    }

    using var context = new CompanyDbContext();
    var project = new Project
    {
        Name = name,
        StartDate = startDate,
        EndDate = endDate
    };

    context.Projects.Add(project);
    context.SaveChanges();

    Console.WriteLine($"\n Project added! ID: {project.ProjectId}");
    Console.ReadKey();
}

//  EDIT 

void EditDepartment()
{
    Console.Clear();
    Console.WriteLine("=== Edit Department ===\n");

    using var context = new CompanyDbContext();
    var departments = context.Departments.AsNoTracking().ToList();

    if (!departments.Any())
    {
        Console.WriteLine("No departments found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Available Departments:");
    foreach (var d in departments)
        Console.WriteLine($"  [{d.DepartmentId}] {d.Name}");

    Console.Write("\nEnter Department ID to edit: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("\nInvalid ID.");
        Console.ReadKey();
        return;
    }

    var dept = context.Departments.Find(id);
    if (dept == null)
    {
        Console.WriteLine("\nDepartment not found.");
        Console.ReadKey();
        return;
    }

    Console.Write($"New Name (current: {dept.Name}): ");
    string newName = Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrEmpty(newName))
    {
        Console.WriteLine("\nName cannot be empty.");
        Console.ReadKey();
        return;
    }

    dept.Name = newName;
    context.SaveChanges();

    Console.WriteLine("\n Department updated successfully!");
    Console.ReadKey();
}

void EditEmployee()
{
    Console.Clear();
    Console.WriteLine("=== Edit Employee ===\n");

    using var context = new CompanyDbContext();
    var employees = context.Employees.Include(e => e.Department).AsNoTracking().ToList();

    if (!employees.Any())
    {
        Console.WriteLine("No employees found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Available Employees:");
    foreach (var e in employees)
        Console.WriteLine($"  [{e.EmployeeId}] {e.FirstName} {e.LastName} - {e.Department?.Name}");

    Console.Write("\nEnter Employee ID to edit: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("\nInvalid ID.");
        Console.ReadKey();
        return;
    }

    var emp = context.Employees.Find(id);
    if (emp == null)
    {
        Console.WriteLine("\nEmployee not found.");
        Console.ReadKey();
        return;
    }

    Console.Write($"New First Name (current: {emp.FirstName}): ");
    string newFirst = Console.ReadLine()?.Trim() ?? "";

    Console.Write($"New Last Name (current: {emp.LastName}): ");
    string newLast = Console.ReadLine()?.Trim() ?? "";

    var departments = context.Departments.AsNoTracking().ToList();
    Console.WriteLine("\nAvailable Departments:");
    foreach (var d in departments)
        Console.WriteLine($"  [{d.DepartmentId}] {d.Name}");

    Console.Write($"New Department ID (current: {emp.DepartmentId}): ");
    string deptInput = Console.ReadLine()?.Trim() ?? "";

    if (!string.IsNullOrEmpty(newFirst)) emp.FirstName = newFirst;
    if (!string.IsNullOrEmpty(newLast)) emp.LastName = newLast;
    if (int.TryParse(deptInput, out int newDeptId) &&
        departments.Any(d => d.DepartmentId == newDeptId))
        emp.DepartmentId = newDeptId;

    context.SaveChanges();

    Console.WriteLine("\n Employee updated successfully!");
    Console.ReadKey();
}

void EditProject()
{
    Console.Clear();
    Console.WriteLine("=== Edit Project ===\n");

    using var context = new CompanyDbContext();
    var projects = context.Projects.AsNoTracking().ToList();

    if (!projects.Any())
    {
        Console.WriteLine("No projects found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Available Projects:");
    foreach (var p in projects)
    {
        string end = p.EndDate.HasValue ? p.EndDate.Value.ToString() : "Ongoing";
        Console.WriteLine($"  [{p.ProjectId}] {p.Name} | {p.StartDate} → {end}");
    }

    Console.Write("\nEnter Project ID to edit: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("\nInvalid ID.");
        Console.ReadKey();
        return;
    }

    var project = context.Projects.Find(id);
    if (project == null)
    {
        Console.WriteLine("\nProject not found.");
        Console.ReadKey();
        return;
    }

    Console.Write($"New Name (current: {project.Name}): ");
    string newName = Console.ReadLine()?.Trim() ?? "";

    Console.Write($"New Start Date (current: {project.StartDate}) or Enter to skip: ");
    string startInput = Console.ReadLine()?.Trim() ?? "";

    Console.Write($"New End Date (current: {project.EndDate?.ToString() ?? "Ongoing"}) or Enter to skip: ");
    string endInput = Console.ReadLine()?.Trim() ?? "";

    if (!string.IsNullOrEmpty(newName)) project.Name = newName;

    if (!string.IsNullOrEmpty(startInput) &&
        DateOnly.TryParse(startInput, out DateOnly newStart))
        project.StartDate = newStart;

    if (!string.IsNullOrEmpty(endInput) &&
        DateOnly.TryParse(endInput, out DateOnly newEnd))
        project.EndDate = newEnd;

    context.SaveChanges();

    Console.WriteLine("\n Project updated successfully!");
    Console.ReadKey();
}

//  DISPLAY 

void DisplayDepartments()
{
    Console.Clear();
    Console.WriteLine("=== Departments ===\n");

    using var context = new CompanyDbContext();
    var departments = context.Departments
        .Include(d => d.Employees)
        .AsNoTracking()
        .ToList();

    if (!departments.Any())
    {
        Console.WriteLine("No departments found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine($"{"ID",-5} {"Name",-25} {"Employees",-10}");
    Console.WriteLine(new string('-', 40));

    foreach (var d in departments)
        Console.WriteLine($"{d.DepartmentId,-5} {d.Name,-25} {d.Employees.Count,-10}");

    Console.WriteLine($"\nTotal: {departments.Count} departments.");
    Console.ReadKey();
}

void DisplayEmployees()
{
    Console.Clear();
    Console.WriteLine("=== Employees ===\n");

    using var context = new CompanyDbContext();
    var employees = context.Employees
        .Include(e => e.Department)
        .AsNoTracking()
        .ToList();

    if (!employees.Any())
    {
        Console.WriteLine("No employees found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine($"{"ID",-5} {"First Name",-15} {"Last Name",-15} {"Department",-20}");
    Console.WriteLine(new string('-', 55));

    foreach (var e in employees)
        Console.WriteLine($"{e.EmployeeId,-5} {e.FirstName,-15} {e.LastName,-15} {e.Department?.Name ?? "N/A",-20}");

    Console.WriteLine($"\nTotal: {employees.Count} employees.");
    Console.ReadKey();
}

void DisplayProjects()
{
    Console.Clear();
    Console.WriteLine("=== Projects ===\n");

    using var context = new CompanyDbContext();
    var projects = context.Projects
        .Include(p => p.EmployeeProjects)
            .ThenInclude(ep => ep.Employee)
        .AsNoTracking()
        .ToList();

    if (!projects.Any())
    {
        Console.WriteLine("No projects found.");
        Console.ReadKey();
        return;
    }

    foreach (var p in projects)
    {
        string end = p.EndDate.HasValue ? p.EndDate.Value.ToString() : "Ongoing";
        Console.WriteLine($"[{p.ProjectId}] {p.Name}  |  Start: {p.StartDate}  |  End: {end}");

        if (p.EmployeeProjects.Any())
        {
            Console.WriteLine("    Assigned Employees:");
            foreach (var ep in p.EmployeeProjects)
                Console.WriteLine($"      - {ep.Employee.FirstName} {ep.Employee.LastName}  ({ep.Role})");
        }
        else
        {
            Console.WriteLine("    No employees assigned yet.");
        }
        Console.WriteLine();
    }

    Console.WriteLine($"Total: {projects.Count} projects.");
    Console.ReadKey();
}

//  ASSIGN 

void AssignEmployeeToProject()
{
    Console.Clear();
    Console.WriteLine("=== Assign Employee to Project ===\n");

    using var context = new CompanyDbContext();
    var employees = context.Employees.AsNoTracking().ToList();
    var projects = context.Projects.AsNoTracking().ToList();

    if (!employees.Any() || !projects.Any())
    {
        Console.WriteLine("Make sure you have both Employees and Projects added first.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Employees:");
    foreach (var e in employees)
        Console.WriteLine($"  [{e.EmployeeId}] {e.FirstName} {e.LastName}");

    Console.Write("\nEmployee ID: ");
    if (!int.TryParse(Console.ReadLine(), out int empId) ||
        !employees.Any(e => e.EmployeeId == empId))
    {
        Console.WriteLine("\nInvalid Employee ID.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("\nProjects:");
    foreach (var p in projects)
        Console.WriteLine($"  [{p.ProjectId}] {p.Name}");

    Console.Write("\nProject ID: ");
    if (!int.TryParse(Console.ReadLine(), out int projId) ||
        !projects.Any(p => p.ProjectId == projId))
    {
        Console.WriteLine("\nInvalid Project ID.");
        Console.ReadKey();
        return;
    }

    bool alreadyAssigned = context.EmployeeProjects
        .Any(ep => ep.EmployeeId == empId && ep.ProjectId == projId);

    if (alreadyAssigned)
    {
        Console.WriteLine("\nThis employee is already assigned to this project.");
        Console.ReadKey();
        return;
    }

    Console.Write("Role (e.g. Developer, Tester): ");
    string role = Console.ReadLine()?.Trim() ?? "Member";

    var ep = new EmployeeProject
    {
        EmployeeId = empId,
        ProjectId = projId,
        Role = string.IsNullOrEmpty(role) ? "Member" : role
    };

    context.EmployeeProjects.Add(ep);
    context.SaveChanges();

    Console.WriteLine("\n Assignment saved successfully!");
    Console.ReadKey();
}

//DELETE
void DeleteDepartment()
{
    Console.Clear();
    Console.WriteLine("=== Delete Department ===\n");

    using var context = new CompanyDbContext();
    var departments = context.Departments
        .Include(d => d.Employees)
        .AsNoTracking()
        .ToList();

    if (!departments.Any())
    {
        Console.WriteLine("No departments found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Available Departments:");
    foreach (var d in departments)
        Console.WriteLine($"  [{d.DepartmentId}] {d.Name} | Employees: {d.Employees.Count}");

    Console.Write("\nEnter Department ID to delete: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("\nInvalid ID.");
        Console.ReadKey();
        return;
    }

    var dept = context.Departments.Include(d => d.Employees).FirstOrDefault(d => d.DepartmentId == id);
    if (dept == null)
    {
        Console.WriteLine("\nDepartment not found.");
        Console.ReadKey();
        return;
    }

    if (dept.Employees.Any())
    {
        Console.WriteLine($"\n⚠ Cannot delete! This department has {dept.Employees.Count} employee(s).");
        Console.ReadKey();
        return;
    }

    Console.Write($"\nAre you sure you want to delete '{dept.Name}'? (y/n): ");
    if (Console.ReadLine()?.Trim().ToLower() != "y")
    {
        Console.WriteLine("\nCancelled.");
        Console.ReadKey();
        return;
    }

    context.Departments.Remove(dept);
    context.SaveChanges();

    Console.WriteLine("\n✔ Department deleted successfully!");
    Console.ReadKey();
}

void DeleteEmployee()
{
    Console.Clear();
    Console.WriteLine("=== Delete Employee ===\n");

    using var context = new CompanyDbContext();
    var employees = context.Employees
        .Include(e => e.Department)
        .AsNoTracking()
        .ToList();

    if (!employees.Any())
    {
        Console.WriteLine("No employees found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Available Employees:");
    foreach (var e in employees)
        Console.WriteLine($"  [{e.EmployeeId}] {e.FirstName} {e.LastName} - {e.Department?.Name}");

    Console.Write("\nEnter Employee ID to delete: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("\nInvalid ID.");
        Console.ReadKey();
        return;
    }

    var emp = context.Employees.Find(id);
    if (emp == null)
    {
        Console.WriteLine("\nEmployee not found.");
        Console.ReadKey();
        return;
    }

    Console.Write($"\nAre you sure you want to delete '{emp.FirstName} {emp.LastName}'? (y/n): ");
    if (Console.ReadLine()?.Trim().ToLower() != "y")
    {
        Console.WriteLine("\nCancelled.");
        Console.ReadKey();
        return;
    }

    context.Employees.Remove(emp);
    context.SaveChanges();

    Console.WriteLine("\n✔ Employee deleted successfully!");
    Console.ReadKey();
}

void DeleteProject()
{
    Console.Clear();
    Console.WriteLine("=== Delete Project ===\n");

    using var context = new CompanyDbContext();
    var projects = context.Projects
        .Include(p => p.EmployeeProjects)
        .AsNoTracking()
        .ToList();

    if (!projects.Any())
    {
        Console.WriteLine("No projects found.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine("Available Projects:");
    foreach (var p in projects)
    {
        string end = p.EndDate.HasValue ? p.EndDate.Value.ToString() : "Ongoing";
        Console.WriteLine($"  [{p.ProjectId}] {p.Name} | {p.StartDate} → {end} | Assigned: {p.EmployeeProjects.Count}");
    }

    Console.Write("\nEnter Project ID to delete: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("\nInvalid ID.");
        Console.ReadKey();
        return;
    }

    var project = context.Projects
        .Include(p => p.EmployeeProjects)
        .FirstOrDefault(p => p.ProjectId == id);

    if (project == null)
    {
        Console.WriteLine("\nProject not found.");
        Console.ReadKey();
        return;
    }


    if (project.EmployeeProjects.Any())
        context.EmployeeProjects.RemoveRange(project.EmployeeProjects);

    context.Projects.Remove(project);
    context.SaveChanges();

    Console.WriteLine("\n Project deleted successfully!");
    Console.ReadKey();
}