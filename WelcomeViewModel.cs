<UserControl x:Class="TextEditor.Wpf.View.StatusBar"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006" 
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008" 
             xmlns:local="clr-namespace:TextEditor.Wpf.View"
             mc:Ignorable="d" 
             d:DesignHeight="40" d:DesignWidth="800">
    <Grid Background="#F5F5F5">
        <Grid.ColumnDefinitions>
            <ColumnDefinition />
            <ColumnDefinition />
        </Grid.ColumnDefinitions>

        <StackPanel Orientation="Horizontal" VerticalAlignment="Center" Margin="10,5,5,5">
            <TextBlock Text="{Binding FileName}" FontSize="12"></TextBlock>

            <TextBlock Text="KB used: " FontSize="12" Margin="25,0,0,0" ></TextBlock>
            <ContentPresenter Content="{Binding KbUsed}"></ContentPresenter>

        </StackPanel>

    </Grid>
</UserControl>
