import pandas as pd
import sys

file_path = "/Users/jasonp/Documents/AI 研究中心/客戶專案/inventory/種子村.xlsx"

try:
    # Read all sheets to see what's inside
    xl = pd.ExcelFile(file_path)
    print(f"Sheets: {xl.sheet_names}")
    
    for sheet_name in xl.sheet_names:
        print(f"\n--- Sheet: {sheet_name} ---")
        df = pd.read_excel(file_path, sheet_name=sheet_name, header=None)
        print(df.head(10).to_string())
except Exception as e:
    print(f"Error reading Excel file: {e}")
