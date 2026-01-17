# 猿人角色图片导入指南

## 文件夹说明
此文件夹用于存放"猿人时代"游戏中4个猿人角色的图片。

## 已创建的猿人对象
在场景中已经创建了4个猿人对象，位置如下：
- **ApeTop** - 位于屏幕上方（中心上方600像素）
- **ApeBottom** - 位于屏幕下方（中心下方600像素）
- **ApeLeft** - 位于屏幕左侧（中心左侧400像素）
- **ApeRight** - 位于屏幕右侧（中心右侧400像素）

## 导入步骤

### 1. 准备图片文件
准备4张猿人的小图像（推荐尺寸：200x200像素或更大），文件格式支持：.png, .jpg, .jpeg等

### 2. 将图片放入此文件夹
将你的猿人图片文件复制到此 `Characters` 文件夹中。

### 3. 在Unity编辑器中设置图片属性
1. 在 Unity 编辑器中，打开 Project 窗口
2. 导航到 `Assets/Textures/Characters/` 文件夹
3. 选择你刚导入的图片文件
4. 在 Inspector 窗口中，找到 **Texture Type** 设置
5. 将 **Texture Type** 从 "Default" 改为 **"Sprite (2D and UI)"**
6. 点击 **Apply** 按钮

### 推荐的图片导入设置：
- **Texture Type**: Sprite (2D and UI)
- **Max Size**: 512 或更高（根据你的图片分辨率）
- **Compression**: 根据需求选择
- **Filter Mode**: Bilinear（平滑）或 Point（像素风格）
- **Pixels Per Unit**: 100（默认值）

### 4. 将图片分配给对应的猿人对象
在 Hierarchy 窗口中，展开 **Canvas** 对象，你会看到4个猿人对象：

#### ApeTop（上方猿人）
1. 选择 **Canvas > ApeTop**
2. 在 Inspector 窗口中找到 **Image** 组件
3. 将 **Source Image** 字段设置为你的第一个猿人图片

#### ApeBottom（下方猿人）
1. 选择 **Canvas > ApeBottom**
2. 在 Inspector 窗口中找到 **Image** 组件
3. 将 **Source Image** 字段设置为你的第二个猿人图片

#### ApeLeft（左侧猿人）
1. 选择 **Canvas > ApeLeft**
2. 在 Inspector 窗口中找到 **Image** 组件
3. 将 **Source Image** 字段设置为你的第三个猿人图片

#### ApeRight（右侧猿人）
1. 选择 **Canvas > ApeRight**
2. 在 Inspector 窗口中找到 **Image** 组件
3. 将 **Source Image** 字段设置为你的第四个猿人图片

## 调整位置和大小（可选）
如果需要调整猿人的位置或大小：
- **位置调整**：在 Inspector 窗口的 RectTransform 组件中，修改 **Pos X** 和 **Pos Y** 值
- **大小调整**：在 RectTransform 组件中，修改 **Width** 和 **Height** 值（当前设置为200x200）

## 注意事项
- 每个猿人对象都启用了 **Preserve Aspect**，图片会保持原始宽高比
- 猿人对象位于UI层（Layer 5），会显示在背景图片之上
- 如果图片是透明的PNG格式，透明部分会正确显示

