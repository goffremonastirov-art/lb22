<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:viewModels="clr-namespace:TextEditor.Wpf.ViewModel"
                    xmlns:views="clr-namespace:TextEditor.Wpf.View">
    <DataTemplate DataType="{x:Type viewModels:WelcomeViewModel}">
        <views:WelcomeView />
    </DataTemplate>
    <DataTemplate DataType="{x:Type viewModels:MainAreaViewModel}">
        <views:MainArea />
    </DataTemplate>

    <DataTemplate DataType="{x:Type viewModels:TreeViewModel}">
        <views:TreeViewExplorer />
    </DataTemplate>
    <DataTemplate DataType="{x:Type viewModels:TextAreaViewModel}">
        <views:TextArea />
    </DataTemplate>
    <DataTemplate DataType="{x:Type viewModels:TabsRowViewModel}">
        <views:TabsRow />
    </DataTemplate>

    <DataTemplate DataType="{x:Type viewModels:StatusBarViewModel}">
        <views:StatusBar />
    </DataTemplate>
    <DataTemplate DataType="{x:Type viewModels:MenuBarViewModel}">
        <views:MenuBar />
    </DataTemplate>

    <DataTemplate DataType="{x:Type viewModels:LanguageOptionsViewModel}">
        <views:LanguageOptions />
    </DataTemplate>
    <DataTemplate DataType="{x:Type viewModels:TextOptionsViewModel}">
        <views:TextOptions />
    </DataTemplate>
</ResourceDictionary>