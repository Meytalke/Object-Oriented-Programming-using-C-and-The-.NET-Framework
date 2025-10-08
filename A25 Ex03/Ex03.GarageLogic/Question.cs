using System;
using System.Collections.Generic;

namespace Ex03.GarageLogic
{
    public class Question
    {
        private string m_Text;
        private readonly Type r_ExpectedValueType;
        private readonly object r_MinValue;
        private object m_MaxValue;
        private readonly eStringConstraints r_Constraints;
        private readonly List<string> r_AllowedValues;
        private object m_Answer;

        public Question(string i_Text, Type i_ExpectedValueType,
            object i_MinValue, object i_MaxValue, eStringConstraints i_Constraints, List<string> i_AllowedValues = null)
        {
            this.m_Text = i_Text;
            this.r_ExpectedValueType = i_ExpectedValueType;
            this.r_MinValue = i_MinValue;
            this.m_MaxValue = i_MaxValue;
            this.r_Constraints = i_Constraints;
            this.r_AllowedValues = i_AllowedValues;
            this.m_Answer = null;
        }

        public string Text
        {
            get
            {
                return this.m_Text;
            }

            set
            {
                this.m_Text = value;
            }
        }

        public Type ExpectedValueType
        {
            get
            {
                return this.r_ExpectedValueType;
            }
        }

        public object MinValue
        {
            get
            {
                return this.r_MinValue;
            }
        }

        public object MaxValue
        {
            get
            {
                return this.m_MaxValue;
            }

            set
            {
                this.m_MaxValue = value;
            }
        }

        public eStringConstraints Constraints
        {
            get
            {
                return this.r_Constraints;
            }
        }

        public List<string> AllowedValues
        {
            get
            {
                return this.r_AllowedValues;
            }
        }

        public object Answer
        {
            get
            {
                return this.m_Answer;
            }

            set
            {
                this.m_Answer = value;
            }
        }
    }
}
