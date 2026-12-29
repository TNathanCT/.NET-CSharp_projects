Console.WriteLine(IsBalanced("([]{})")); // True
Console.WriteLine(IsBalanced("([)]"));   // False
Console.WriteLine(IsBalanced("(("));     // False
Console.WriteLine(IsBalanced(")"));      // False
Console.WriteLine(IsBalanced(""));       // True

static bool IsBalanced(string text)
{
    var expected = new Stack<char>();

    foreach (char c in text)
    {
        switch (c)
        {
            case '(':
                expected.Push(')');
                break;

            case '[':
                expected.Push(']');
                break;

            case '{':
                expected.Push('}');
                break;

            case ')' or ']' or '}':
                if (!expected.TryPop(out char closing) || closing != c)
                    return false;
                break;
        }
    }

    if (expected.Count == 0)
    {
        return true;
    }
    return false;


        //I didn't know these existed. Had to look it all up to understand.
        /*
        expected.Push(')')
        expected.Peek()
        expected.Pop()
        */


    //throw new NotImplementedException();
}
