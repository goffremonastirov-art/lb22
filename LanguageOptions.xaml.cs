<Project Sdk="Microsoft.NET.Sdk">

  <ItemGroup>
    <None Remove="Images\arrow.png" />
    <None Remove="Images\folder_icon.png" />
    <None Remove="Images\upload_file.png" />
    <None Remove="Images\x_cancel.png" />
  </ItemGroup>

  <ItemGroup>
    <Content Include="logo.ico" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\TextEditor.Model\TextEditor.Model.csproj" />
  </ItemGroup>

  <ItemGroup>
    <Resource Include="Images\folder_icon.png" />
    <Resource Include="Images\upload_file.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
    <Resource Include="Images\x_cancel.png" />
  </ItemGroup>

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <UseWPF>true</UseWPF>
    <ApplicationIcon>logo.ico</ApplicationIcon>
  </PropertyGroup>

</Project>
