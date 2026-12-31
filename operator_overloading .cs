//operator overloading -

using System;
class OpOv{

public int x,y;

public OpOv(){

}

public OpOv(int a,int b){
x=a;
y=b;
}

public static OpOv operator +(OpOv q,OpOv w){
OpOv e=new OpOv();

e.x=q.x+w.x;
e.y=q.y+w.y;

return e;

}

public void display(){
Console.WriteLine("value 1="+x);
Console.WriteLine("value 2="+y);
}


static void Main(){

OpOv a=new OpOv(1,1);
OpOv b=new OpOv(2,2);

OpOv c=a+b;
c.display();

}


}



