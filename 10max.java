import java.util.Scanner;
import java.util.Arrays;

class 10max
{
    public static void main(String args[])
    {
        Scanner sc = new Scanner(System.in);

        int a[] = new int[10];

        System.out.println("Enter 10 numbers!");

        for(int i = 0; i < 10; i++)
        {
            a[i] = sc.nextInt();
        }

        Arrays.sort(a);

        System.out.println("max1 = " + a[9]);
        System.out.println("max2 = " + a[8]);
        System.out.println("max3 = " + a[7]);

        sc.close();
    }
}