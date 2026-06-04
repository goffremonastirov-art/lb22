<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:sys="clr-namespace:System;assembly=mscorlib"
                    xmlns:modelStatus="clr-namespace:TextEditor.Model.Status;assembly=TextEditor.Model"
                    xmlns:local="clr-namespace:TextEditor.Wpf"
                    >
    <DataTemplate DataType="{x:Type sys:Double}">
        <TextBlock Text="{Binding StringFormat={}{0:N2}}"></TextBlock>
    </DataTemplate>

</ResourceDictionary>