<UserControl x:Class="TextEditor.Wpf.View.MenuBar"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006" 
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008" 
             xmlns:local="clr-namespace:TextEditor.Wpf.View"
             mc:Ignorable="d" 
             d:DesignHeight="40" d:DesignWidth="800">
    <Menu>
        <MenuItem Header="{DynamicResource Menu_File}">
            <MenuItem Header="{DynamicResource Menu_Save}" Command="{Binding SaveCommand}"/>
            <MenuItem Header="{DynamicResource Menu_Options}" Click="MenuItem_Options_Click"/>
        </MenuItem>
        <MenuItem Header="{DynamicResource Menu_Edit}">
            <MenuItem Header="{DynamicResource Menu_Copy}" Command="ApplicationCommands.Copy" />
            <MenuItem Header="{DynamicResource Menu_Paste}" Command="ApplicationCommands.Paste" />
            <MenuItem Header="{DynamicResource Menu_Cut}" Command="ApplicationCommands.Cut" />
        </MenuItem>
        <MenuItem Header="{DynamicResource Menu_View}">
        </MenuItem>
        <MenuItem Header="{DynamicResource Menu_Help}" Click="MenuItem_Help_Click">
        </MenuItem>
    </Menu>
</UserControl>
