<UserControl x:Class="TextEditor.Wpf.View.TabsRow"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006" 
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008" 
             xmlns:local="clr-namespace:TextEditor.Wpf.View"
             mc:Ignorable="d" 
             d:DesignHeight="40" d:DesignWidth="800">
    <Grid Background="White">
        <ListView SelectionMode="Single" BorderThickness="0" HorizontalAlignment="Left" VerticalAlignment="Center" 
                  ItemsSource="{Binding OpenTabs}"
                  SelectedItem="{Binding CurrentTab, Mode=TwoWay, UpdateSourceTrigger=PropertyChanged}">
            <ListView.ItemsPanel>
                <ItemsPanelTemplate>
                    <StackPanel Orientation="Horizontal"/>
                </ItemsPanelTemplate>
            </ListView.ItemsPanel>

            <ListView.ItemTemplate>
                <DataTemplate>
                    <Grid Background="Transparent">
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width="8*"/>
                            <ColumnDefinition Width="2*"/>
                        </Grid.ColumnDefinitions>
                        <TextBlock Text="{Binding DocumentName}" />
                        <Button Grid.Column="1" 
                                Background="Transparent" 
                                BorderThickness="0" 
                                Height="12" 
                                Margin="10,0,0,0"
                                Command="{Binding CloseCommand}">
                            <Image Grid.Column="1" Source="/Images/x_cancel.png" Height="12"/>

                        </Button>
                    </Grid>
                </DataTemplate>
            </ListView.ItemTemplate>
        </ListView>
    </Grid>
</UserControl>
