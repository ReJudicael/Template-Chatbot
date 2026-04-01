using System;
using System.Linq;
using UnityEngine.Serialization;

namespace Expression
{
    [Serializable]
    public class Variables
    {
        public Variable[] content;

        public void InitVariables()
        {
            if (content == null)
                return;
            foreach (var variable in content)
                variable.Init();
        }
        
        public Variable FindVariableByName(string variableName)
        {
            return content?.FirstOrDefault(variable => variable.name == variableName);
        }
        
        public Variable FindOrCreateVariable(string variableName)
        {
            var existingVariable = FindVariableByName(variableName);

            if (existingVariable != null)
                return existingVariable;

            var newVariable = new Variable
            {
                name = variableName
            };

            Array.Resize(ref content, content.Length + 1);
            content[^1] = newVariable;

            return newVariable;
        }
        
        public bool GetBooleanFromString(string condition)
        {
            return ExpressionEvaluator.GetBooleanFromString(this, condition);
        }
        
        public void EvaluateVariableFromString(string variableName, string expressionVariable)
        {
            ExpressionEvaluator.SetValueFromString(this, variableName, expressionVariable);
        }
    }
    
    [Serializable]
    public class Variable
    {
        public string name;
        public int value;
        public int defaultValue;

        public void Init()
        {
            value = defaultValue;
        }
    }
}