using System;

class Employee {

 int id;
string name;

public Employee(){
id=0;
name="unknown";
}

public Employee(int id){
this.id=id;
name="unknown";
}

public Employee(int i,string n){
id=i;
name=n;
}

public void div(){
Console.WriteLine("id="+id+"\nname="+name);
}


static void Main(){

Employee c1=new Employee();
Employee c2=new Employee (83);
Employee c3=new Employee(43,"nrp");
c1.div();
c2.div();
c3.div();

}

}


