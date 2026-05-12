using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._2.OOP
{
    internal class Course
    {
        //----Encapsulation begin----
        private string _nameCourse;  //field

        //public string NameCourse    //property
        //{
        //    get { return _nameCourse; }  //get method
        //    set { _nameCourse = value; } //set method
        //}

        public string NameCourse    //Short Hand property
        { get; set; }
        //----Encapsulation end----
    
    }
}
