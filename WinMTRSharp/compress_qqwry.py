#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
纯deflate流压缩脚本
使用最大压缩率将qqwry.dat压缩为qqwry.daz
支持标准zlib deflate和Zopfli两种压缩方式
"""

import zlib
import os
import sys

try:
    import zopfli
    from zopfli.zlib import compress as zopfli_compress
    ZOPFLI_AVAILABLE = True
    print("调试: zopfli模块导入成功，使用 zopfli.zlib.compress API")
except ImportError as e:
    ZOPFLI_AVAILABLE = False
    print(f"调试: zopfli模块未安装: {e}")
except Exception as e:
    ZOPFLI_AVAILABLE = False
    print(f"调试: zopfli模块导入或检测失败: {e}")


def compress_deflate_zlib(input_file, output_file, compression_level=9):
    """
    使用zlib进行纯deflate流压缩
    
    Args:
        input_file: 输入文件路径
        output_file: 输出文件路径
        compression_level: 压缩级别（0-9），9为最大压缩率
    
    Returns:
        压缩是否成功
    """
    try:
        # 读取输入文件
        print(f"正在读取: {input_file}")
        with open(input_file, 'rb') as f:
            data = f.read()
        
        input_size = len(data)
        print(f"原始大小: {input_size:,} 字节 ({input_size / 1024 / 1024:.2f} MB)")
        
        # 创建纯deflate压缩对象
        # wbits=-15 表示生成纯deflate流（不包含头部和尾部）
        compressor = zlib.compressobj(
            level=compression_level,
            method=zlib.DEFLATED,
            wbits=-15,
            memLevel=9,
            strategy=zlib.Z_DEFAULT_STRATEGY
        )
        
        # 执行压缩
        compressed_data = compressor.compress(data) + compressor.flush()
        
        output_size = len(compressed_data)
        print(f"压缩后大小: {output_size:,} 字节 ({output_size / 1024 / 1024:.2f} MB)")
        print(f"压缩率: {(1 - output_size / input_size) * 100:.2f}%")
        
        # 写入输出文件
        print(f"正在写入: {output_file}")
        with open(output_file, 'wb') as f:
            f.write(compressed_data)
        
        print(f"压缩完成！")
        return True
        
    except FileNotFoundError:
        print(f"错误: 找不到输入文件 {input_file}")
        return False
    except Exception as e:
        print(f"错误: {e}")
        return False


def compress_deflate_zopfli(input_file, output_file, iterations=50):
    """
    使用Zopfli进行纯deflate流压缩（更高压缩率）
    
    Args:
        input_file: 输入文件路径
        output_file: 输出文件路径
        iterations: Zopfli迭代次数，越大压缩率越高但时间越长
    
    Returns:
        压缩是否成功
    """
    try:
        # 读取输入文件
        print(f"正在读取: {input_file}")
        with open(input_file, 'rb') as f:
            data = f.read()
        
        input_size = len(data)
        print(f"原始大小: {input_size:,} 字节 ({input_size / 1024 / 1024:.2f} MB)")
        
        # 使用Zopfli压缩为zlib格式，然后提取纯deflate流
        print("正在使用Zopfli压缩（高压缩率模式，速度较慢）...")
        zlib_data = zopfli_compress(data, numiterations=iterations)
        
        # 去除zlib头部(2字节)和尾部(4字节 adler32)
        compressed_data = zlib_data[2:-4]
        
        output_size = len(compressed_data)
        print(f"压缩后大小: {output_size:,} 字节 ({output_size / 1024 / 1024:.2f} MB)")
        print(f"压缩率: {(1 - output_size / input_size) * 100:.2f}%")
        
        # 写入输出文件
        print(f"正在写入: {output_file}")
        with open(output_file, 'wb') as f:
            f.write(compressed_data)
        
        print(f"压缩完成！")
        return True
        
    except FileNotFoundError:
        print(f"错误: 找不到输入文件 {input_file}")
        return False
    except Exception as e:
        print(f"错误: {e}")
        return False


def main():
    """主函数"""
    # 默认文件名
    input_file = "qqwry.dat"
    output_file = "qqwry.daz"
    use_zopfli = ZOPFLI_AVAILABLE  # 如果Zopfli可用，默认使用
    
    # 解析命令行参数
    for i, arg in enumerate(sys.argv[1:], 1):
        if arg == "--zopfli" or arg == "-z":
            use_zopfli = True
        elif arg == "--zlib" or arg == "-d":
            use_zopfli = False
        elif arg == "--help" or arg == "-h":
            print("纯deflate流压缩工具")
            print()
            print("用法: python compress_qqwry.py [选项] [输入文件] [输出文件]")
            print()
            print("选项:")
            print("  -z, --zopfli    使用Zopfli压缩（更高压缩率，速度较慢）")
            print("  -d, --zlib      使用标准zlib deflate压缩（速度快）")
            print("  -h, --help       显示帮助信息")
            print()
            print("说明:")
            print("  Zopfli比标准deflate高3-8%的压缩率，但压缩时间长100倍左右")
            print("  如果未安装Zopfli，将自动使用zlib")
            print()
            print("安装Zopfli: pip install zopfli")
            return 0
        elif not arg.startswith("-"):
            if i == len(sys.argv) - 2:  # 输入文件
                input_file = arg
            elif i == len(sys.argv) - 1:  # 输出文件
                output_file = arg
    
    # 检查输入文件是否存在
    if not os.path.exists(input_file):
        print(f"错误: 输入文件 '{input_file}' 不存在")
        print(f"用法: python {sys.argv[0]} [选项] [输入文件] [输出文件]")
        print(f"帮助: python {sys.argv[0]} --help")
        sys.exit(1)
    
    print("=" * 60)
    print("纯deflate流压缩工具")
    print("=" * 60)
    print(f"输入文件: {input_file}")
    print(f"输出文件: {output_file}")
    print(f"压缩算法: {'Zopfli (高压缩率)' if use_zopfli else 'zlib deflate (速度快)'}")
    if not ZOPFLI_AVAILABLE and use_zopfli:
        print("  注意: Zopfli未安装，将使用zlib")
        print("  安装Zopfli: pip install zopfli")
    print("=" * 60)
    
    # 执行压缩
    success = False
    if use_zopfli and ZOPFLI_AVAILABLE:
        success = compress_deflate_zopfli(input_file, output_file)
    else:
        success = compress_deflate_zlib(input_file, output_file)
    
    if success:
        print("=" * 60)
        print("成功！")
        sys.exit(0)
    else:
        print("=" * 60)
        print("失败！")
        sys.exit(1)


if __name__ == "__main__":
    main()
