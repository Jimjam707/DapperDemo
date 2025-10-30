namespace DapperDemo;

public interface IDeparmentRepository
{
    public IEnumerable<Department> GetDepartments();
    public void InsertDepartment(string newDepartmentName);
}