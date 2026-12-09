using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Belus.Common
{
    public static class MethodHelper
    {
        //This method is an alternative to doing this:
        //System.Reflection.MethodInfo m = typeof(Rule).GetMethod("Process");
        //This approach is strongly typed
        public static MethodInfo GetMethod<T>(System.Linq.Expressions.Expression<Action<T>> expression)
        {
            var member = expression.Body as System.Linq.Expressions.MethodCallExpression;

            if (member is {})
                return member.Method;

            throw new ArgumentException("Expression is not a method.", nameof(expression));
        }
    }
}
