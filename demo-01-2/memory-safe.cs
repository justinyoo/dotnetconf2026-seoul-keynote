#:property LangVersion=preview
#:property Features=updated-memory-safety-rules
#:property AllowUnsafeBlocks=true

int value = 42;
int* p = Pass(&value);

unsafe
{
    Console.WriteLine(*p);
}

static int* Pass(int* p) => p;