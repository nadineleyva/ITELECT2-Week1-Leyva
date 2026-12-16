var task1 = new AssignmentTask("ITELEC2 Week 1 Lab", 100);
var task2 = new AssignmentTask("ITELEC2 Week 2 OOP Prototype", 50);

Console.WriteLine(task1.Submit(95));

Console.WriteLine(task1.Submit(100));

Console.WriteLine(task1.IsSubmitted);

Console.WriteLine(task2.Submit(48));