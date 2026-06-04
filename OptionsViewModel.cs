<UserControl x:Class="TextEditor.Wpf.View.TextOptions"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006" 
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008" 
             xmlns:local="clr-namespace:TextEditor.Wpf.View"
             mc:Ignorable="d" 
             d:DesignHeight="450" d:DesignWidth="800">
    <Grid Background="White">
        <Grid.RowDefinitions>
            <RowDefinition Height="40" />
            <RowDefinition Height="40"/>
            <RowDefinition />
        </Grid.RowDefinitions>

        <StackPanel Margin="10,0,0,0" Orientation="Horizontal" VerticalAlignment="Center">
            <TextBlock Text="{DynamicResource Options_FontSize}"/>
            <TextBox Text="{Binding SelectedFontSize}" Width="50" Margin="10,0,0,0" MaxLines="1" MaxLength="2"/>
        </StackPanel>
    </Grid>
</UserControl>
