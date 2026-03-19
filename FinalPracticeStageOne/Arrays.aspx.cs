using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Arrays : System.Web.UI.Page
{
    //1D Array
    int[] aaray1 = { 1, 3, 5, 7, 8 };

    //2D Array
    int[,] aaray2 = new int[2, 3] {
        { 1,4,6},
        { 5,7,8}
    };

    //Jagged Array - Syntax
    //datatype[][] arrayName = new datatype[rows][];


    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btn_array_Click(object sender, EventArgs e)
    {
        //1D Array
        foreach (int a1 in aaray1)
        {
            Response.Write(" " + a1 + " ");
        }
        Response.Write("<br/>");

        //2D Array
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Response.Write(" " + aaray2[i, j] + " ");
            }

        }
        Response.Write("<br/>");


        //Jagged Array Can't be declared and initialized on class level
        int[][] jaggedArray = new int[3][];
        jaggedArray[0] = aaray1; // Passing the Reference of the other array 
        jaggedArray[1] = new int[4] {2,5,7,8};
        jaggedArray[2] = new int[2] {5,3};

        //2D Array
        for (int i = 0; i < jaggedArray.Length; i++) // Accesing the 1st Array  
        {
            for (int j = 0; j < jaggedArray[i].Length; j++) // Looping through the 1st array through the Length of the array
            {
                Response.Write(" " + jaggedArray[i][j] + " "); // Printing the element of each row
            }
        }


    }
}