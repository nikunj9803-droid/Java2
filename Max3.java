import java.util.Scanner;

class Max3
{
    public static void main(String args[])
    {
        Scanner sc = new Scanner(System.in);

        int a, b, c, max;

        System.out.println("Enter three numbers:");

        a = sc.nextInt();
        b = sc.nextInt();
        c = sc.nextInt();

        max = a;

        if(b > max)
        {
            max = b;
        }

        if(c > max)
        {
            max = c;
        }

        System.out.println("Maximum Number: " + max);

        sc.close();
    }
}