<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  
  <xsl:template match="/">
    <html>
      <head>
        <meta charset="utf-8"/>
        <title>Danh sách Khách hàng</title>
        <style>
          * { margin: 0; padding: 0; box-sizing: border-box; }
          body { 
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; 
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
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
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white; 
            padding: 30px;
            text-align: center;
          }
          .header h1 { 
            font-size: 32px; 
            margin-bottom: 10px;
            text-shadow: 2px 2px 4px rgba(0,0,0,0.2);
          }
          .stats {
            display: flex;
            justify-content: center;
            padding: 20px;
            background: #f8f9fa;
            border-bottom: 2px solid #e9ecef;
          }
          .stat-box {
            text-align: center;
            padding: 15px 40px;
          }
          .stat-number {
            font-size: 36px;
            font-weight: bold;
            color: #f5576c;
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
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white;
          }
          th { 
            padding: 15px; 
            text-align: left;
            font-weight: 600;
            font-size: 14px;
            text-transform: uppercase;
          }
          tbody tr:nth-child(even) { background-color: #f8f9fa; }
          tbody tr:hover { 
            background-color: #ffe0e6;
            transform: scale(1.01);
            transition: all 0.3s ease;
          }
          td { 
            padding: 15px; 
            border-bottom: 1px solid #dee2e6;
            font-size: 14px;
          }
          .customer-id {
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
            <h1>👥 DANH SÁCH KHÁCH HÀNG</h1>
            <p>Hệ thống Quản lý Thuê Xe</p>
          </div>
          
          <div class="stats">
            <div class="stat-box">
              <div class="stat-number"><xsl:value-of select="count(//Customer)"/></div>
              <div class="stat-label">Tổng số khách hàng</div>
            </div>
          </div>
          
          <xsl:choose>
            <xsl:when test="count(//Customer) > 0">
              <table>
                <thead>
                  <tr>
                    <th>Mã KH</th>
                    <th>Họ và Tên</th>
                    <th>Số điện thoại</th>
                    <th>Email</th>
                    <th>Địa chỉ</th>
                    <th>CCCD</th>
                  </tr>
                </thead>
                <tbody>
                  <xsl:apply-templates select="//Customer">
                    <xsl:sort select="CustomerID" data-type="number"/>
                  </xsl:apply-templates>
                </tbody>
              </table>
            </xsl:when>
            <xsl:otherwise>
              <div class="no-data">
                <p>❌ Không tìm thấy khách hàng nào!</p>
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
  
  <xsl:template match="Customer">
    <tr>
      <td class="customer-id"><xsl:value-of select="CustomerID"/></td>
      <td><strong><xsl:value-of select="FullName"/></strong></td>
      <td><xsl:value-of select="Phone"/></td>
      <td><xsl:value-of select="Email"/></td>
      <td><xsl:value-of select="Address"/></td>
      <td><xsl:value-of select="CitizenID"/></td>
    </tr>
  </xsl:template>
  
</xsl:stylesheet>
