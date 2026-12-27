
namespace Unit4_MVC_rec.Models
{
    public interface IStudentCRUDInterface
    {
        public List<StudentModel> getAllStudents();
        public IStudentInterface getStudentById(int id);
        public void AddStudent(StudentModel newStudent);
        public void UpdateStudent(int studentId, StudentModel updatedStudent);
        public void DeleteStudent(int studentId);
    }

}