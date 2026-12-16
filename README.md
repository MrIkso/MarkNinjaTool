# MarkNinjaTool
![License](https://img.shields.io/badge/License-MIT-blue.svg)
![Language](https://img.shields.io/badge/Language-C%23-purple.svg)
![Platform](https://img.shields.io/badge/Platform-Windows-teal.svg)

A tool for conver ``.tex`` and ``.str`` files from **Mark of the Ninja Remastered**

## Disclaimer
This project is intended for educational and research purposes only. The authors are not responsible for any damage caused to your game files. Always back up your archives before modifying them. Required .NET 10 for running

## How to Use

### Text Operations (.str)
```bash
# Decode .str to text
MarkNinjaTool.exe decode-str <input.str> <output.txt>

# Encode CSV to .str
MarkNinjaTool.exe encode-str <input.csv> <output.str>
```
### Single Texture Conversion (.tex / .dds)
```bash
# Convert .tex to .dds (output path is optional)
MarkNinjaTool.exe decode-tex <input.tex> [output.dds]
MarkNinjaTool.exe tex2dds <input.tex> [output.dds]

# Convert .dds to .tex (output path is optional)
MarkNinjaTool.exe encode-tex <input.dds> [output.tex]
MarkNinjaTool.exe dds2tex <input.dds> [output.tex]
```
### Batch Texture Conversion from folder
```bash
# Convert all .tex files in a folder to .dds
MarkNinjaTool.exe tex-folder <folder_path>

# Convert all .dds files in a folder to .tex
MarkNinjaTool.exe dds-folder <folder_path>
```    
## Acknowledgments
Special thanks to the developers of any third-party libraries and information used in this project:
- [BCnEncoder.Net](https://github.com/Nominom/BCnEncoder.NET)
- [CsvHelper](https://github.com/joshclose/csvhelper)