#include "pch.h"

extern "C" 
{
    int __stdcall getmin(const int* values, int count)
    {
        int minimum = values[0];

        for (int i = 1; i < count; ++i) 
        {
            if (values[i] < minimum)
                minimum = values[i];
        }

        return minimum;
    }

    int __stdcall getmax(const int* values, int count)
    {
        int maximum = values[0];

        for (int i = 1; i < count; ++i) 
        {
            if (values[i] > maximum) 
                maximum = values[i];
        }

        return maximum;
    }
}