using System;
using System.Collections.Generic;
using System.Linq;
using NCalc;
using UnityEngine;

namespace Expression
{
    public static class ExpressionEvaluator
    {
        public static void SetValueFromString(Variables variables, string variableName, string expression)
        {
            var expr = new NCalc.Expression(expression);

            expr.EvaluateParameter += delegate(string name, ParameterArgs args)
            {
                args.Result = variables.FindOrCreateVariable(name).value;
            };

            var result = expr.Evaluate();
            if (result is int intValue)
            {
                variables.FindOrCreateVariable(variableName).value = intValue;
                return;
            }

            Debug.LogWarningFormat("Expression '{0}' did not evaluate to an integer.", expression);
        }
        
        public static bool GetBooleanFromString(Variables variables, string expression)
        {   
            var expr = new NCalc.Expression(expression);

            expr.EvaluateParameter += delegate(string name, ParameterArgs args)
            {
                args.Result = variables.FindOrCreateVariable(name).value;
            };

            var result = expr.Evaluate();
            if (result is bool r)
                return r;

            Debug.LogWarningFormat("Expression '{0}' did not evaluate to a boolean result.", expression);
            return false;
        }
    }
}