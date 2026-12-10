# Lace

**Project Status:** Super Early Development, The features described below represent the intended direction of Lace and are not yet implemented.

Lace is a open source, node based programing environment designed for AV system integration, automation, and control.

The goal of Lace is to replace software such as Crestron's Simpl Windows, or NetLinx Studio with a modern approach to automation development. 
It combines the flexibility of traditional programing with the structure and simplicity of visual programing. 
This allows for AV contractors to more easily make programs without needing a full specialization of software devs. 
This is all while not being tied down to any particular hardware manufacturer or platform.

## Goals
- Combine traditional C# programming with visual node based programming.
- Allow developers to extend the environment through packages and plugins.
- Separate program design from runtime execution.
- Support deployment across different hardware platforms.
- Make complex systems easier to understand, maintain, and debug.
- Keep the core architecture simple without unnecessarily restricting developers.

## How It Works

(Conceptualy, may not be implemented at the current stage of development)

Lace is designed around a desktop programming environment and a separate runtime responsible for executing the resulting program.

1. Import the packages required for a project.
2. Construct and configure a program by connecting nodes within the desktop editor.
3. Build the program by serializing the node graph and bundling its required packages and dependencies.
4. Deploy the resulting program to a compatible Lace runtime.
5. The runtime loads the packages, reconstructs the graph, and begins execution.
6. The desktop environment can connect to the runtime to observe and debug the running program.

## Nodes

Nodes are the fundamental building blocks of a Lace program. Each node exposes functionality through input and output ports while remaining responsible for its own logic.

The intended programming model is primarily event driven, using value changes and action ports to communicate between nodes.

Node definitions can be represented within the desktop editor without executing their runtime logic, allowing programs to be designed independently of their target hardware.

## Packages and Plugins

Packages are the primary means of distributing additional functionality for Lace. A package may contain nodes, plugins, dependencies, and other various resources.

- **Nodes** expose functionality within the visual programming environment.
- **Plugins** extend the runtime and can register shared services through dependency injection.

This allows multiple nodes to share infrastructure such as device connections, communication services, and resource managers without requiring the Lace core to implement or understand them.

A collection of standard functionality is planned to be included with Lace, while additional packages may provide hardware integration, networking, mathematical operations, or other specific functionality.

## Runtime and Platform Independence

The Lace runtime is intended to execute deployed programs independently of the desktop environment.

Platform specific functionality is separated from the core programming and execution systems, allowing support for additional hardware and platforms to be introduced without redesigning the core architecture.

Crestron is an intended initial target, but Lace is not designed exclusively around Crestron hardware.


## Debugging

Lace aims to provide debugging tools that use the original node graph to visualize the observable state and behavior of a deployed system.

### Live Debugging

Observe port values, signal activity, device feedback, and diagnostic information as a program runs.

### Historical Debugging

Record changes and events within a running program, allowing developers and technicians to inspect previous graph states and trace how a problem occurred.

Historical debugging is intended to reconstruct recorded behavior for inspection without reexecuting program logic or interacting with physical hardware.

## Development Status

Lace is currently in early development. Its architecture, APIs, and intended features are subject to change as the project progresses.

## License

Unless otherwise specified, all source code in this repository
is licensed under the Mozilla Public License 2.0 (MPL-2.0).

See the LICENSE file for details.