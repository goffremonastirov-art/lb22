<UserControl x:Class="TextEditor.Wpf.View.TreeViewExplorer"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006" 
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008" 
             xmlns:local="clr-namespace:TextEditor.Wpf.View"
             xmlns:viewModels="clr-namespace:TextEditor.Wpf.ViewModel"
             xmlns:model="clr-namespace:TextEditor.Model;assembly=TextEditor.Model"
             mc:Ignorable="d" 
             d:DesignHeight="400" d:DesignWidth="120">
    <Border BorderThickness="1" BorderBrush="#ebebeb">
        <Grid Background="#f9f9f9">
            <TreeView ItemsSource="{Binding FilesInfo}">
                <TreeView.ItemContainerStyle>
                    <Style TargetType="TreeViewItem">
                        <EventSetter Event="Expanded" Handler="TreeViewItem_Expanded"></EventSetter>
                        <EventSetter Event="MouseDoubleClick" Handler="TreeViewItem_MouseDoubleClick"></EventSetter>
                    </Style>
                </TreeView.ItemContainerStyle>
                <TreeView.Resources>
                    <HierarchicalDataTemplate DataType="{x:Type model:FileNode}" ItemsSource="{Binding Children}">
                        <StackPanel Orientation="Horizontal" VerticalAlignment="Center" HorizontalAlignment="Left" Margin="0,0,0,0">
                            <Image x:Name="folderIcon" Source="/Images/folder_icon.png" Width="15" Margin="0,0,0,0" Visibility="Hidden"></Image>
                            <TextBlock Text="{Binding Name}"/>
                        </StackPanel>
                        <HierarchicalDataTemplate.Triggers>
                            <DataTrigger Binding="{Binding IsDirectory}" Value="True">
                                <Setter TargetName="folderIcon" Property="Visibility" Value="Visible"></Setter>
                            </DataTrigger>
                        </HierarchicalDataTemplate.Triggers>
                    </HierarchicalDataTemplate>
                </TreeView.Resources>
            </TreeView>
        </Grid>
    </Border>
</UserControl>
