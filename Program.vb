Imports System.Runtime.InteropServices

Friend Module Program

    ' NOTE: Compile C++ source code first: `g++ -shared -o memory_hack.dll memory_hack.cpp`
    '       This requires MSYS2 (for Windows) or GCC (for Linux/MacOS).
#Region "Memory hacking methods"
    ''' <summary>
    ''' Writes a byte to memory at the specified address.
    ''' </summary>
    ''' <param name="addr">The memory address to write to.</param>
    ''' <param name="val">The byte value to write.</param>
    Private Declare Unicode Sub Poke Lib "memory_hack.dll" Alias "poke_mem" _
        (addr As IntPtr, val As Byte)

    ''' <summary>
    ''' Reads a byte from memory at the specified address.
    ''' </summary>
    ''' <param name="addr">The memory address to read from.</param>
    ''' <returns>The byte value read from memory.</returns>
    Private Declare Unicode Function Peek Lib "memory_hack.dll" Alias "peek_mem" _
        (addr As IntPtr) As Byte
#End Region

    ''' <summary>
    ''' Gets the memory address of the element at the specified index in the array.
    ''' </summary>
    ''' <param name="arr">The array to get the address of.</param>
    ''' <param name="i">The index of the element to get the address of.</param>
    ''' <returns>The memory address of the element at the specified index.</returns>
    Public Function GetBufferAddr(arr As Byte(), i As Integer) As IntPtr
        Return Marshal.UnsafeAddrOfPinnedArrayElement(arr, i)
    End Function

    ''' <summary>
    ''' Sorts a byte array using the Miracle Sort algorithm, using P/Invoke to directly
    ''' access memory and simulate cosmic ray hits.
    ''' </summary>
    ''' <param name="byteArray">The byte array to sort.</param>
    ''' <param name="logger">The logger action to use for logging progress.
    ''' Defaults to <see cref="Console.WriteLine"/>.</param>
    ''' <returns>The sorted byte array.</returns>
    Public Function MiracleSort(
        byteArray As Byte(),
        Optional logger As Action(Of String) = Nothing
    ) As Byte()
        Dim IsSorted = Function(arr As Byte()) As Boolean
                           For i As Integer = 0 To arr.Length - 2
                               If arr(i) > arr(i + 1) Then Return False
                           Next i
                           Return True
                       End Function

        Const MILESTONE As Long = 50000
        logger = If(logger, AddressOf Console.WriteLine)
        Dim sorted As Byte() = CType(byteArray.Clone(), Byte())
        Dim iterations As Long = 0
        Dim lastDisplayIteration As Long = 0

        While Not IsSorted(sorted)
            Dim randIdx As Integer = Random.Shared.Next(sorted.Length)
            Dim addr As IntPtr = GetBufferAddr(sorted, randIdx)

            Dim current As Byte = Peek(addr)
            Dim bitToFlip As Integer = Random.Shared.Next(8)
            Dim newValue As Byte = CByte(current Xor (1 << bitToFlip))
            Poke(addr, newValue)

            iterations += 1
            If iterations - lastDisplayIteration >= MILESTONE Then
                logger.Invoke($"Iteration {iterations:N0}: [{String.Join(", ", sorted)}]")
                lastDisplayIteration = iterations
            End If
        End While

        logger.Invoke($"Miracle occurred after {iterations:N0} cosmic ray hits!")
        Return sorted
    End Function

    Friend Sub Main()
        Dim testArray As Byte() = {5, 3, 8, 1, 9, 2, 7, 4, 6}
        Console.WriteLine("Original array: " & String.Join(", ", testArray))
        Console.WriteLine("Waiting for cosmic rays to sort the array...")
        Console.WriteLine()

        Dim sortedArray = MiracleSort(testArray)
        Console.WriteLine()
        Console.WriteLine("Sorted array: " & String.Join(", ", sortedArray))
    End Sub
End Module