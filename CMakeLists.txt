cmake_minimum_required(VERSION 3.27)
project(PokerLogViewer NONE)

add_custom_target(build ALL
    COMMAND dotnet build PokerLogViewer.sln -c Release
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)