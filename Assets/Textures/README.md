# 背景图片导入指南

## 步骤 1: 将图片文件放入此文件夹
将你的背景图片文件（支持格式：.png, .jpg, .jpeg等）复制到此 `Textures` 文件夹中。

## 步骤 2: 在Unity编辑器中设置图片属性
1. 在 Unity 编辑器中，打开 Project 窗口
2. 导航到 `Assets/Textures/` 文件夹
3. 选择你刚导入的图片文件
4. 在 Inspector 窗口中，找到 **Texture Type** 设置
5. 将 **Texture Type** 从 "Default" 改为 **"Sprite (2D and UI)"**
6. 点击 **Apply** 按钮

### 推荐的图片导入设置：
- **Texture Type**: Sprite (2D and UI)
- **Max Size**: 2048 或更高（根据你的图片分辨率）
- **Compression**: 根据需求选择（None 用于最佳质量，Compressed 用于减小文件大小）
- **Filter Mode**: Bilinear（平滑）或 Point（像素风格）

## 步骤 3: 将图片分配给背景
1. 在 Hierarchy 窗口中，展开 **Canvas** 对象
2. 选择 **BackgroundImage** 子对象
3. 在 Inspector 窗口中找到 **Image** 组件
4. 将 **Source Image** 字段设置为你的背景图片（从 Project 窗口拖拽图片，或点击圆圈图标选择）

## 步骤 4: 验证显示效果
- 图片应该会自动填充整个屏幕
- 由于 `Preserve Aspect` 已启用，图片会保持原始宽高比
- 图片会以覆盖模式显示（可能会裁剪部分内容以填满屏幕）

## 注意事项
- 推荐使用 1080x1920 或更高分辨率的竖屏图片以获得最佳效果
- 如果图片是横屏的，可能需要调整图片或使用不同的适配方式

