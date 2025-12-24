using System.Drawing;
using task1;
 
Person[] people = new Person[3];
var teacher1 = new Teacher("Askar");
Console.WriteLine(teacher1.Explain());
people[0] = teacher1;

var student1 = new Student("Ashur");
people[1] = student1;
Console.WriteLine(student1.Study());


var student2 = new Student("Nekruz");
people[2] = student2;

foreach (var person in people)
{
    Console.WriteLine(person.Name);
}
