using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Rendering;

public class SimpleList<T> : ISimpleList<T>
{
    const int defaultSize = 4;
    private T[] array;
    private int count = 0;

    public T this[int index] { get => this[index]; set { this[index] = value; } }

    public int Count { get { return count; } }
       
    public SimpleList()
    {
        array = new T[defaultSize];
    }

    public SimpleList(int size)
    {
        array = new T[size];
    }

    public void Add(T item)
    {
        if (array.Length < count)
        {
            // duplicar array y agregar espacio
            int newArrayLenght = array.Length * 2;
            T[] duplicateArray = new T[newArrayLenght];

            for (int i = 0; i < array.Length; i++)
            {
                duplicateArray[i] = array[i];
            }

            array = duplicateArray;
        }

        array[count] = item;
        count++;
    }

    public void AddRange(T[] collection)
    {
        if (array.Length < count)
        {
            // duplicar array y agregar espacio
            int newArrayLenght = array.Length * 2;
            T[] duplicateArray = new T[newArrayLenght];

            for (int i = 0; i < array.Length; i++)
            {
                duplicateArray[i] = array[i];
            }

            array = duplicateArray;
        }

        foreach (T item in collection)
        {
            array[count] = item;
            count++;
        }
    }

    public void Clear()
    {
        foreach (T item in array)
        {
            array[count] = default;
        }
    }

    public bool Remove(T item)
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[count].Equals(item))
            {
                array[count] = default;
                break;
            }
        }

        if (item == null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
