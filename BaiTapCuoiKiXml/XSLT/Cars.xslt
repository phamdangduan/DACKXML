<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  
  <xsl:template match="/">
    <html>
      <head>
        <meta charset="utf-8"/>
        <title>Danh sách Xe</title>
        <style>
          * { margin: 0; padding: 0; box-sizing: border-box; }
          body { 
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; 
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            padding: 20px;
            min-height: 100vh;
          }
          .container { 
            max-width: 1200px; 
            margin: 0 auto; 
            background: white;
            border-radius: 15px;
            box-shadow: 0 10px 40px rgba(0,0,0,0.2);
            overflow: hidden;
          }
          .header { 
            background: linear-gradient(135deg, #2962FF 0%, #1976D2 100%);
            color: white; 
            padding: 30px;
            text-align: center;
          }
          .header h1 { 
            font-size: 32px; 
            margin-bottom: 10px;
            text-shadow: 2px 2px 4px rgba(0,0,0,0.2);
          }
          .header p { 
            font-size: 16px; 
            opacity: 0.9;
          }
          .stats {
            display: flex;
            justify-content: space-around;
            padding: 20px;
            background: #f8f9fa;
            border-bottom: 2px solid #e9ecef;
          }
          .stat-box {
            text-align: center;
            padding: 15px;
          }
          .stat-number {
            font-size: 32px;
            font-weight: bold;
            color: #2962FF;
          }
          .stat-label {
            font-size: 14px;
            color: #6c757d;
            margin-top: 5px;
          }
          table { 
            width: 100%; 
            border-collapse: collapse;
          }
          thead {
            background: linear-gradient(135deg, #2962FF 0%, #1976D2 100%);
            color: white;
          }
          th { 
            padding: 15px; 
            text-align: left;
            font-weight: 600;
            font-size: 14px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
          }
          tbody tr {
            transition: all 0.3s ease;
          }
          tbody tr:nth-child(even) { 
            background-color: #f8f9fa; 
          }
          tbody tr:hover { 
            background-color: #e3f2fd;
            transform: scale(1.01);
            box-shadow: 0 2px 8px rgba(41, 98, 255, 0.2);
          }
          td { 
            padding: 15px; 
            border-bottom: 1px solid #dee2e6;
            font-size: 14px;
          }
          .status {
            display: inline-block;
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
          }
          .status-available {
            background: #d4edda;
            color: #155724;
          }
          .status-rented {
            background: #fff3cd;
            color: #856404;
          }
          .status-maintenance {
            background: #f8d7da;
            color: #721c24;
          }
          .price {
            color: #28a745;
            font-weight: bold;
            font-size: 15px;
          }
          .car-id {
            color: #6c757d;
            font-weight: 600;
          }
          .no-data {
            text-align: center;
            padding: 50px;
            color: #6c757d;
            font-size: 18px;
          }
          .footer {
            text-align: center;
            padding: 20px;
            background: #f8f9fa;
            color: #6c757d;
            font-size: 14px;
          }
        </style>
      </head>
      <body>
        <div class="container">
          <div class="header">
            <h1>🚗 DANH SÁCH XE CHO THUÊ</h1>
            <p>Hệ thống Quản lý Thuê Xe</p>
          </div>
          
          <div class="stats">
            <div class="stat-box">
              <div class="stat-number"><xsl:value-of select="count(//Car)"/></div>
              <div class="stat-label">Tổng số xe</div>
            </div>
            <div class="stat-box">
              <div class="stat-number"><xsl:value-of select="count(//Car[Status='Có sẵn'])"/></div>
              <div class="stat-label">Xe có sẵn</div>
            </div>
            <div class="stat-box">
              <div class="stat-number"><xsl:value-of select="count(//Car[Status='Đang thuê'])"/></div>
              <div class="stat-label">Đang cho thuê</div>
            </div>
          </div>
          
          <xsl:choose>
            <xsl:when test="count(//Car) > 0">
              <table>
                <thead>
                  <tr>
                    <th>Mã Xe</th>
                    <th>Biển Số</th>
                    <th>Tên Xe</th>
                    <th>Hãng</th>
                    <th>Loại</th>
                    <th>Giá/Ngày</th>
                    <th>Trạng Thái</th>
                  </tr>
                </thead>
                <tbody>
                  <xsl:apply-templates select="//Car">
                    <xsl:sort select="CarID" data-type="number"/>
                  </xsl:apply-templates>
                </tbody>
              </table>
            </xsl:when>
            <xsl:otherwise>
              <div class="no-data">
                <p>❌ Không tìm thấy xe nào!</p>
              </div>
            </xsl:otherwise>
          </xsl:choose>
          
          <div class="footer">
            <p>© 2024 Hệ thống Quản lý Thuê Xe - Được tạo bằng XSLT</p>
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
  
  <xsl:template match="Car">
    <tr>
      <td class="car-id"><xsl:value-of select="CarID"/></td>
      <td><strong><xsl:value-of select="LicensePlate"/></strong></td>
      <td><xsl:value-of select="CarName"/></td>
      <td><xsl:value-of select="Brand"/></td>
      <td><xsl:value-of select="Type"/></td>
      <td class="price"><xsl:value-of select="format-number(PricePerDay, '#,###')"/> VNĐ</td>
      <td>
        <xsl:choose>
          <xsl:when test="Status='Có sẵn'">
            <span class="status status-available">✓ Có sẵn</span>
          </xsl:when>
          <xsl:when test="Status='Đang thuê'">
            <span class="status status-rented">⏳ Đang thuê</span>
          </xsl:when>
          <xsl:otherwise>
            <span class="status status-maintenance">🔧 Bảo trì</span>
          </xsl:otherwise>
        </xsl:choose>
      </td>
    </tr>
  </xsl:template>
  
</xsl:stylesheet>
