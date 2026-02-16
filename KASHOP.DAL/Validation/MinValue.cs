using System;
using System.ComponentModel.DataAnnotations;

namespace KASHOP.DAL.Validation;

public class MinValue : ValidationAttribute
{
    private readonly int _length ;
    public MinValue(int length = 10)
    {
        _length = length;
    }
    public override bool IsValid(object? value)
    {
        if (value is decimal val)
        {
            if(val > _length)
                return true;     
        } 
        return false;
    }
    public override string FormatErrorMessage(string name)
    {
        return $"{name} is inValid ";
    }
}
