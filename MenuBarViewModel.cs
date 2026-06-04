<Window x:Class="TextEditor.Wpf.View.OptionsWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
        xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
        xmlns:local="clr-namespace:TextEditor.Wpf.View"
        mc:Ignorable="d"
        Title="TextEditor Options" MinHeight="450" MinWidth="800">
    <Grid Background="#f0f0f0">
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="15*" MaxWidth="200" />
            <ColumnDefinition Width="85*"/>
        </Grid.ColumnDefinitions>
        <Grid.RowDefinitions>
            <RowDefinition  Height="5*" MaxHeight="40"/>
            <RowDefinition  Height="90*"/>
            <RowDefinition  Height="5*" MaxHeight="40"/>
        </Grid.RowDefinitions>

        <Border BorderBrush="Black" BorderThickness="0,0,0,1" Grid.ColumnSpan="2" Margin="0,0,0,5">
            <Grid Background="White">
                <TextBlock Text="{DynamicResource Options_Header}" HorizontalAlignment="Center" VerticalAlignment="Center" />

            </Grid>
        </Border>

        <Border Grid.Row="1" Margin="5,5,5,5" BorderBrush="Black" BorderThickness="1">
            <Grid Background="White">
                <StackPanel Orientation="Vertical" Margin="0,5,0,5">
                    <Button Background="White" 
                            HorizontalAlignment="Left" 
                            BorderThickness="0" 
                            Content="{DynamicResource Options_General}"
                            Margin="5,0,0,10"></Button>
                    <Button Background="White" 
                            HorizontalAlignment="Left" 
                            BorderThickness="0" 
                            Content="{DynamicResource Options_Text}" 
                            Margin="5,0,0,10"
                            Command="{Binding ChangeViewModelCommand}" CommandParameter="1"></Button>
                    <Button 
                        Background="White" 
                        HorizontalAlignment="Left" 
                        BorderThickness="0" 
                        Content="{DynamicResource Options_Language}"
                        Margin="5,0,0,10"
                        Command="{Binding ChangeViewModelCommand}" CommandParameter="2"></Button>
                </StackPanel>
            </Grid>
        </Border>

        <Border Grid.Row="1" Grid.Column="1" Margin="5,5,5,5" BorderBrush="Black" BorderThickness="1">
            <ContentControl Content="{Binding CurrentViewModel}"/>
        </Border>

        <Border Grid.Row="2" Grid.ColumnSpan="2" Margin="0,5,0,0" BorderBrush="Black" BorderThickness="0,1,0,0">
            <Grid Background="White">
                <StackPanel Orientation="Horizontal" HorizontalAlignment="Right" VerticalAlignment="Center">
                    <Button 
                        Content="{DynamicResource Btn_Save}" 
                        Width="60" Height="20" 
                        Margin="0,0,25,0" 
                        Command="{Binding SaveOptionsCommand}"
                        Click="Close_Click"/>
                    <Button 
                        Content="{DynamicResource Btn_Cancel}" 
                        Width="50" Height="20"
                        Margin="0,0,25,0" 
                        Click="Close_Click" />
                </StackPanel>
            </Grid>
        </Border>
    </Grid>
</Window>
