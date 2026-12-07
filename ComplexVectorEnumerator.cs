using System;
using System.Collections;
using System.Collections.Generic;

namespace cSharp3
{
    public class ComplexVectorEnumerator : IEnumerator<ComplexNumber>
    {
        private List<ComplexNumber> _elements;
        private int _position = -1;

        public ComplexVectorEnumerator(List<ComplexNumber> elements)
        {
            _elements = elements;
        }

        public bool MoveNext()
        {
            _position++;
            return (_position < _elements.Count);
        }

        public void Reset()
        {
            _position = -1;
        }

        public ComplexNumber Current
        {
            get
            {
                try
                {
                    return _elements[_position];
                }
                catch (IndexOutOfRangeException)
                {
                    throw new InvalidOperationException();
                }
            }
        }

        object IEnumerator.Current => Current;

        public void Dispose() { }
    }
}