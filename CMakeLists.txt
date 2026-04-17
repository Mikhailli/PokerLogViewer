cmake_minimum_required(VERSION 3.15)
project(PokerLogViewer)

# Копируем решение и проект в build папку
file(COPY "${CMAKE_CURRENT_SOURCE_DIR}/PokerLogViewer.sln" DESTINATION "${CMAKE_CURRENT_BINARY_DIR}")
file(COPY "${CMAKE_CURRENT_SOURCE_DIR}/PokerLogViewer" DESTINATION "${CMAKE_CURRENT_BINARY_DIR}")

# Собираем проект
add_custom_target(BuildPokerLogViewer ALL
    COMMAND dotnet build PokerLogViewer/PokerLogViewer.csproj -c Release
    WORKING_DIRECTORY ${CMAKE_CURRENT_BINARY_DIR}
    COMMENT "Building PokerLogViewer"
)

# Для удобства - цель запуска
add_custom_target(RunPokerLogViewer
    COMMAND dotnet run --project PokerLogViewer/PokerLogViewer.csproj
    WORKING_DIRECTORY ${CMAKE_CURRENT_BINARY_DIR}
    DEPENDS BuildPokerLogViewer
)