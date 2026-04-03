# TerrariaGplToJson

> [!IMPORTANT]
> 本工具用于转换论坛的[Terraria Full Palette](https://forums.terraria.org/index.php?threads/every-unique-possible-tile-wall-color-combination-map-overlay.112723/)
> 提供的GIMP Palette文件

用于将输入的`orgin.gpl`文件转换为`color_tils.json`文件的工具，转换后会根据OTAPI生成Tile类型和Paint类型的枚举值，以便于二次开发

### 输入GPL格式
```gpl
GIMP Palette
Name: Terraria Full Palette
Columns: 0
#
151	107	75	Dirt (None)
151	0	0	Dirt (Red)
151	75	0	Dirt (Orange)
```

### 输出JSON格式

```json
[
  {
    "type": 0,
    "paint": 0,
    "color": {
      "r": 151,
      "g": 107,
      "b": 75
    }
  },
  {
    "type": 0,
    "paint": 1,
    "color": {
      "r": 151,
      "g": 0,
      "b": 0
    }
  },
  {
    "type": 0,
    "paint": 2,
    "color": {
      "r": 151,
      "g": 75,
      "b": 0
    }
  }
]
```

### 源地址

[Extracting-Terraria-Map-Colors](https://github.com/RussDev7/Extracting-Terraria-Map-Colors)
