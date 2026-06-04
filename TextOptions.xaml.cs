<UserControl x:Class="TextEditor.Wpf.View.MainArea"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006" 
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008" 
             xmlns:local="clr-namespace:TextEditor.Wpf.View"
             mc:Ignorable="d" 
             d:DesignHeight="450" d:DesignWidth="800">
    <Grid>
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="90*" />
            <ColumnDefinition Width="5"/>
            <ColumnDefinition Width="10*" MaxWidth="500"/>
        </Grid.ColumnDefinitions>
        <Grid.RowDefinitions>
            <RowDefinition Height="30*" MaxHeight="50" />
            <RowDefinition Height="5"/>
            <RowDefinition Height="970*"/>
        </Grid.RowDefinitions>

        <GridSplitter Grid.Row="1" HorizontalAlignment="Stretch"/>
        <GridSplitter Grid.Column="1" Grid.Row="2" HorizontalAlignment="Stretch"/>

        <ContentControl Content="{Binding TabsRowViewModel}" />

        <ContentControl Grid.Row="2" Grid.Column="0" Content="{Binding TextAreaViewModel}"/>

        <ContentControl Grid.RowSpan="2" Grid.Column="3" Grid.Row="2" Content="{Binding TreeViewModel}"/>
        
    </Grid>
</UserControl>
