# DataDemo 数据访问与验证演示模块

## 概述

DataDemo 是一个展示 .NET 中各种数据访问和验证技术的演示模块，包含以下功能：

- **EF Core 数据模型演示** - 展示 Entity Framework Core 的模型定义、CRUD操作、查询和迁移
- **LINQ 数据模型演示** - 展示 LINQ 查询、连接、聚合等操作
- **Dapper 应用演示** - 展示 Dapper ORM 的使用方法
- **数据验证和数据注解演示** - 展示 .NET 数据注解验证功能
- **Fluent 验证框架演示** - 展示 FluentValidation 框架的使用

## 测试方法

### 方法一：通过 Web 界面测试（推荐）

1. 运行主项目：`dotnet run`
2. 打开浏览器访问：`http://localhost:5028` 或 `https://localhost:7148`
3. 在首页上点击相应的数据演示功能链接
4. 演示结果将会在新标签页中以 JSON 格式显示

### 方法二：通过 Swagger API 文档测试

1. 运行主项目：`dotnet run`
2. 打开浏览器访问：`http://localhost:5028/swagger`
3. 找到 `DataDemo` 控制器下的 API 接口
4. 点击相应接口的 "Try it out" 按钮
5. 点击 "Execute" 按钮运行演示

### 方法三：通过自定义控制台程序测试

1. 确保 `TestEfCoreDemo.cs` 已创建
2. 修改主项目的 Program.cs，将 `DataDemo.TestEfCoreDemo.Main` 设置为入口点，或创建单独的控制台项目

## API 接口说明

- `GET /api/DataDemo/efcore` - 运行 EF Core 模型演示
- `GET /api/DataDemo/linq` - 运行 LINQ 数据模型演示
- `GET /api/DataDemo/dapper` - 运行 Dapper 应用演示
- `GET /api/DataDemo/validation` - 运行数据验证演示
- `GET /api/DataDemo/fluent` - 运行 Fluent 验证演示

## 注意事项

1. 部分演示可能需要数据库连接，请确保 `appsettings.json` 中的数据库连接字符串正确配置
2. 如果遇到 "未授权" 错误，请先通过 `/Login` 页面登录系统
3. 演示结果会在浏览器中以 JSON 格式返回，可以使用浏览器插件美化显示效果

## 项目结构

```
DataDemo/
├── DapperDemo.cs           # Dapper ORM 演示
├── DataValidationDemo.cs   # 数据注解验证演示
├── EfCoreDemo.cs           # EF Core 演示
├── FluentValidationDemo.cs # FluentValidation 框架演示
├── LinqDemo.cs             # LINQ 查询演示
├── Program.cs              # 演示程序主入口（控制台版）
├── TestEfCoreDemo.cs       # 单独的 EF Core 测试程序
└── README.md              # 本文档
```

## 技术栈

- .NET 8.0
- Entity Framework Core
- Dapper
- FluentValidation
- LINQ