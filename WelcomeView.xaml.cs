<UserControl x:Class="TextEditor.Wpf.View.TextArea"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006" 
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008" 
             xmlns:local="clr-namespace:TextEditor.Wpf.View"
             mc:Ignorable="d" 
             d:DesignHeight="450" d:DesignWidth="800">
    <UserControl.InputBindings>
        <KeyBinding Key="F1" Command="{Binding ShowContextClueCommand}" />
    </UserControl.InputBindings>
    <Grid>

        <TextBox 
            x:Name="tb_main"
            TextWrapping="Wrap" 
            AcceptsReturn="True" 
            VerticalScrollBarVisibility="Auto" 
            AcceptsTab="True" 
            FontSize="{DynamicResource AppFontSize}" 
            Text="{Binding RawText, UpdateSourceTrigger=PropertyChanged, Delay=500}"
            IsReadOnly="{Binding IsReadOnly, UpdateSourceTrigger=PropertyChanged}"
            MouseMove="tb_main_MouseMove"
            Background="White"
            Foreground="Black"
            FontWeight="Normal">
            <TextBox.InputBindings>
                <KeyBinding Modifiers="Ctrl" Key="S" Command="{Binding SaveCommand}">
                    
                </KeyBinding>
            </TextBox.InputBindings>
        </TextBox>
    </Grid>
</UserControl>
