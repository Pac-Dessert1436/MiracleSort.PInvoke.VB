# MiracleSort.PInvoke.VB

A whimsical implementation of the Miracle Sort algorithm, using **memory hacking** (as well as P/Invoke) to simulate cosmic ray bit flips.

## Overview

Miracle Sort is a theoretical sorting algorithm that relies on cosmic rays to randomly flip bits in memory until the array becomes sorted. This implementation simulates this process using direct memory manipulation via P/Invoke to a native C++ DLL.

> **NOTE:** This project contains raw pointer de-referencing, which is an undefined behavior in C++ code. Use the project with caution.

### How It Works

1. **Memory Hacking**: Uses `peek_mem` and `poke_mem` functions from a C++ DLL to read/write bytes directly to memory addresses
2. **Bit Flip Simulation**: Randomly selects array elements and flips individual bits (simulating cosmic ray interference)
3. **Sort Detection**: Continuously checks if the array is sorted in ascending order
4. **Termination**: Stops when a sorted sequence is found through the "miracle" of random bit flips

## Technical Details

### Components

- **Program.vb**: Main VB.NET module containing the Miracle Sort implementation, with P/Invoke wrapper functions for memory operations
- **memory_hack.cpp**: Native C++ DLL providing low-level memory access

### Algorithm Complexity

- **Average Case**: O(∞) - theoretically could run forever
- **Best Case**: O(n) - if already sorted or lucky enough
- **Worst Case**: O(∞) - may never complete

### Requirements

- .NET 10.0 or later
- C++ compiler (for building the native DLL)
- Windows OS (due to P/Invoke and memory access patterns)

## Example Usage

- Basic usage with the default logger (`Console.WriteLine`):
```vb
Dim testArray As Byte() = {5, 3, 8, 1, 9, 2, 7, 4, 6}
Dim sortedArray = MiracleSort(testArray)
```

- Custom logger usage (writing to a file):
```vb
Dim testArray As Byte() = {5, 3, 8, 1, 9, 2, 7, 4, 6}
Dim sortedArray = MiracleSort(testArray, AddressOf File.WriteAllText)
```

## Building

```bash
# Compile the C++ DLL
g++ -shared -o memory_hack.dll memory_hack.cpp

# Build and run the VB.NET project
dotnet build
dotnet run
```

## Example Output (Using Default Logger)

```
Original array: 5, 3, 8, 1, 9, 2, 7, 4, 6
Waiting for cosmic rays to sort the array...

Iteration 50,000: [177, 240, 229, 164, 194, 24, 121, 116, 4]
Iteration 100,000: [48, 190, 106, 57, 121, 137, 65, 77, 122]
Iteration 150,000: [176, 194, 119, 124, 151, 98, 224, 103, 51]
Iteration 200,000: [57, 204, 120, 49, 119, 55, 90, 166, 176]
Iteration 250,000: [125, 234, 114, 206, 213, 175, 104, 167, 123]
Iteration 300,000: [111, 20, 187, 73, 57, 183, 66, 224, 76]
Miracle occurred after 339,877 cosmic ray hits!

Sorted array: 21, 26, 92, 95, 109, 164, 216, 220, 251
```

## Personal Notes

This project started as a whimsical experiment, but it has come to mean more to me than just code. As I write this, I'm preparing for my third attempt at the postgraduate entrance exam. The path ahead feels uncertain.

Choosing a major I don't truly want feels like settling - like flipping bits randomly and hoping for a sorted array. But what if the "miracle" isn't in the destination, but in the process itself?

This algorithm embodies that feeling: we keep trying, keep flipping bits, keep hoping that eventually, things will fall into place. Maybe success isn't about finding the perfect path, but about having the courage to keep going until the pieces align.

Despite my existential dread, I'm right here, coding away and waiting for my own miracle - whether that's getting into grad school, finding clarity about my future, or simply learning to embrace the uncertainty. **May the cosmic rays be with us all.**

## License

This project is licensed under the BSD 3-Clause License. See the [LICENSE](LICENSE) file for details.