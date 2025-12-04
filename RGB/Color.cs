/*******************************************************
 * Project   : Color-Class
 * File      : Color.cs
 * Author    : Jakob Kitting-Muhr
 * Created   : 10.11.2025
 * Purpose   : color Class
 *             
 * 
 * Input     : ---
 * Output    : ----
 * 
 * Notes     : all Methodes you need to call in Program.cs
 *******************************************************/
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Drawing;
using System.Runtime.Intrinsics.X86;

namespace RGB;

public class Color
{
    private float red;
    private float green;
    private float blue;
    private float alpha;
    public Color(float red, float green, float blue, float alpha)
    {
        if (red < 0 || red > 1 || green < 0 || green > 1 || blue < 0 || blue > 1 || alpha < 0 || alpha > 1)
        {
            throw new Exception("All colors need to be between or exeactly on 0 and 1");
        }
        else
        {
            this.red = red;
            this.green = green;
            this.blue = blue;
            this.alpha = alpha;
        }

    }

    public Color(float red, float green, float blue)
    {
        if (red < 0 || red > 1 || green < 0 || green > 1 || blue < 0 || blue > 1)
        {
            throw new Exception("All Colors need to be between or exactly 0 and 1");
        }
        else
        {
            this.red = red;
            this.green = green;
            this.blue = blue;
            alpha = 1;
        }

    }
    public void SetRGB(int red, int green, int blue)
    {
        if (red < 0 || red > 1 || green < 0 || green > 1 || blue < 0 || blue > 1)
        {
            throw new Exception("All Colors need to be between or exactly 0 and 1");
        }
        else
        {
            this.red = red;
            this.green = green;
            this.blue = blue;
            alpha = 1;
        }

    }

    public void SetAlpha(float alpha)
    {
        if (alpha >= 0 && alpha <= 1)
        {
            this.alpha = alpha;
        }
        else
        {
            throw new Exception("Alpha needs to bee between or exactly on 0 and 1");
        }
    }


    public override string ToString()
    {
        return $"Color({red}, {green}, {blue}, {alpha})";
    }
    public static int ConverttoRGBValue(float rgbcolor)
    {
        Int32 rgbcolorint = Convert.ToInt32((rgbcolor*10));
        return (rgbcolorint*255)/10;
    }
    public void ShowExample()
    {
        float r = ConverttoRGBValue(red);
        float g = ConverttoRGBValue(green);
        float b = ConverttoRGBValue(blue);

 

        Console.WriteLine($"\u001b[48;2;{r};{g};{b}m RGB Hintergrundfarbe aktiv!\u001b[0m");// So gibt mann Farbe in RGB aus



    }
}
