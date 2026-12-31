
//copy constructor:-
using System;
class A{


private int id;
private string name ;
protected char grade;

public A(int i,string n,char d){
id=i;
name=n;
grade=d;

}

public A(A ob){
id=ob.id;
name=ob.name;
grade=ob.grade;
}

public void showData(){
Console.WriteLine("Id="+id);
Console.WriteLine("Name="+name); 
Console.WriteLine("Grade="+grade);

}

}


class CopyCons{
static void Main(){
A d1=new A(11,"harshil",'z');
d1.showData();

A d2=new A(d1);
d2.showData();

}
}


