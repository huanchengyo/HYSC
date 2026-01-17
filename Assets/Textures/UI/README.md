# 面板背景图片导入指南

## 如何导入面板背景图片

### 1. 放置图片文件
将你提供的面板背景图片文件（建议使用PNG格式，支持透明背景）放入以下目录：
```
Assets/Textures/UI/
```

### 2. 在Unity中设置图片导入参数

1. 在Project窗口中选择你导入的图片文件
2. 在Inspector窗口中，设置以下参数：

#### Texture Type（纹理类型）
- 选择：**Sprite (2D and UI)**

#### Pixels Per Unit（每单位像素数）
- 设置为：**100**

#### Filter Mode（过滤模式）
- 选择：**Bilinear**

#### Max Size（最大尺寸）
- 根据你的图片实际大小设置（例如：512、1024、2048等）
- 建议使用图片的原始尺寸或稍大的2的幂次方（512, 1024, 2048等）

#### Compression（压缩）
- 根据需求选择：
  - **None**：无压缩，质量最高
  - **Normal Quality**：正常质量压缩
  - **High Quality**：高质量压缩

### 3. 将图片应用到面板

1. 在Hierarchy窗口中选择 `LeaderSelectionPanel` GameObject
2. 在Inspector窗口中找到 `Image` 组件
3. 将你导入的图片从Project窗口拖拽到 `Source Image` 字段
4. 或者点击 `Source Image` 字段右侧的圆形图标，在弹出的选择窗口中选择你的图片

### 4. 调整图片显示（可选）

如果图片显示不正确，可以调整以下设置：

- **Image Type**：选择 `Simple`（简单模式）
- **Preserve Aspect**：勾选此选项可以保持图片的原始宽高比
- **Set Native Size**：点击此按钮可以将图片恢复到原始尺寸

## 注意事项

1. **图片格式**：建议使用PNG格式，支持透明背景
2. **图片尺寸**：建议使用合适的尺寸，不要过大（会影响性能）也不要过小（会模糊）
3. **透明背景**：如果图片有透明区域，确保Alpha通道正确
4. **文字对比度**：确保文字颜色与背景图片有足够的对比度，保证可读性

## 常见问题

### Q: 图片显示为灰色或无法显示？
A: 检查图片的Texture Type是否设置为 `Sprite (2D and UI)`

### Q: 图片被拉伸变形？
A: 在Image组件中勾选 `Preserve Aspect` 选项

### Q: 图片太大或太小？
A: 调整面板的RectTransform的SizeDelta，或者点击 `Set Native Size` 按钮

