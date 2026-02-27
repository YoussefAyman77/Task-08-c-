using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08
{
    internal class Student : ICloneable
    {
        public int Id { get; set; }
        public string Name  { get; set; }
        public double Grade  { get; set; }

        public Student(int _Id, string _Name, double _Grade)
        {
            Id = _Id;
            Name = _Name;
            Grade = _Grade;
        }
        public Student(Student st)
        {
            Id = st.Id;
            Name = st.Name;
            Grade =st.Grade;
        }
        public override string ToString()
        {
            return $"id is {Id} , name is {Name}, grade is {Grade}";
        }

        public object Clone()
        {
            Student St = new Student(Id, Name, Grade);
            return St ;
        }
    }
}
