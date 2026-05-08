using System;
using System.Reflection.Metadata.Ecma335;

public class Person
{
	public string GetName()
	{
		return "Person";
	}
}

public class Student : Person
{
	public string GetName();
	{
		return "Student";
	}
}

public class People
{
	public string GetName();
	{
		return "People";
	}
}
public class Teacher : Person
{
	public string GetName()
	{
		return "Teacher";
	}
}