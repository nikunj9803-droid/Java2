import java.util.*;

class program10
{
    public static void main(String args[])
    {
        Scanner sc = new Scanner(System.in);

        int array[] = new int[5];

        for (int i = 0; i <= 4; i++)
        {
            array[i] = sc.nextInt();
        }

        Arrays.sort(array);

        System.out.println("Small Number" + array[0]);

        System.out.println("Big Number" + array[4]);
    }
}