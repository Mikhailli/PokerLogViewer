cmake_minimum_required(VERSION 3.27)
project(PokerLogViewer LANGUAGES CSharp)

# Настройки для .NET
set(CMAKE_DOTNET_TARGET_FRAMEWORK "net8.0-windows")
set(CMAKE_DOTNET_TARGET_FRAMEWORK_VERSION "8.0")

# Добавляем WPF приложение
add_executable(PokerLogViewer)

# Рекурсивно находим все .cs файлы в текущей директории
file(GLOB_RECURSE SOURCE_FILES
    "${CMAKE_CURRENT_SOURCE_DIR}/*.cs"
)

# Находим все .xaml файлы
file(GLOB_RECURSE XAML_FILES
    "${CMAKE_CURRENT_SOURCE_DIR}/*.xaml"
)

# Выводим информацию о найденных файлах
message(STATUS "Found ${SOURCE_FILES} CS files")
message(STATUS "Found ${XAML_FILES} XAML files")

# Добавляем все файлы в проект
target_sources(PokerLogViewer PRIVATE
    ${SOURCE_FILES}
    ${XAML_FILES}
)

# Настройка свойств для XAML файлов
set_source_files_properties(${XAML_FILES}
    PROPERTIES
    VS_ITEM_TYPE "Page"
)

# Указываем, что это WPF приложение
set_property(TARGET PokerLogViewer PROPERTY VS_DOTNET_APPLICATION_TYPE "WinExe")

# Устанавливаем Startup object
set_property(TARGET PokerLogViewer PROPERTY VS_DOTNET_STARTUP_OBJECT "PokerLogViewer.App")

# Добавляем ссылки на сборки
set_property(TARGET PokerLogViewer PROPERTY VS_DOTNET_REFERENCES
    "PresentationCore"
    "PresentationFramework"
    "System.Windows.Forms"
    "System.Xaml"
    "WindowsBase"
)

# Включаем nullable и WPF поддержку
set_property(TARGET PokerLogViewer PROPERTY VS_DOTNET_PROPERTIES
    "<Nullable>enable</Nullable>"
    "<UseWPF>true</UseWPF>"
    "<UseWindowsForms>true</UseWindowsForms>"
)

# Копируем ресурсы, если папка существует
if(EXISTS "${CMAKE_CURRENT_SOURCE_DIR}/Resources")
    add_custom_command(TARGET PokerLogViewer POST_BUILD
        COMMAND ${CMAKE_COMMAND} -E copy_directory
            "${CMAKE_CURRENT_SOURCE_DIR}/Resources"
            "$<TARGET_FILE_DIR:PokerLogViewer>/Resources"
        COMMENT "Copying resources to output directory"
    )
endif()