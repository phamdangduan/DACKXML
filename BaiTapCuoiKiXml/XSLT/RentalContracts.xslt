<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  
  <xsl:template match="/">
    <html>
      <head>
        <meta charset="utf-8"/>
        <title>Danh sách Hợp đồng Thuê Xe</title>
        <style>
          * { margin: 0; padding: 0; box-sizing: border-box; }
          body { 
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; 
            background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
            padding: 20px;
            min-height: 100vh;
          }
          .container { 
            max-width: 1400px; 
            margin: 0 auto; 
            background: white;
            border-radius: 15px;
            box-shadow: 0 10px 40px rgba(0,0,0,0.2);
            overflow: hidden;
          }
          .header { 
            background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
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
            color: #00f2fe;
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
            background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
            color: white;
          }
          th { 
            padding: 15px; 
            text-align: left;
            font-weight: 600;
            font-size: 13px;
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
            box-shadow: 0 2px 8px rgba(79, 172, 254, 0.3);
          }
          td { 
            padding: 12px; 
            border-bottom: 1px solid #dee2e6;
            font-size: 13px;
          }
          .contract-id {
            color: #6c757d;
            font-weight: 700;
            font-size: 15px;
          }
          .price {
            color: #28a745;
            font-weight: bold;
            font-size: 14px;
          }
          .status-badge {
            display: inline-block;
            padding: 4px 10px;
            border-radius: 12px;
            font-size: 11px;
            font-weight: 600;
          }
          .status-active {
            background: #fff3cd;
            color: #856404;
          }
          .status-completed {
            background: #d4edda;
            color: #155724;
          }
          .date {
            color: #495057;
            font-size: 13px;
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
          .highlight {
            background: #fff3cd;
            padding: 2px 6px;
            border-radius: 4px;
          }
        </style>
      </head>
      <body>
        <div class="container">
          <div class="header">
            <h1>📋 DANH SÁCH HỢP ĐỒNG THUÊ XE</h1>
            <p>Hệ thống Quản lý Thuê Xe</p>
          </div>
          
          <div class="stats">
            <div class="stat-box">
              <div class="stat-number"><xsl:value-of select="count(//RentalContract)"/></div>
              <div class="stat-label">Tổng hợp đồng</div>
            </div>
            <div class="stat-box">
              <div class="stat-number"><xsl:value-of select="count(//RentalContract[not(ActualReturnDate)])"/></div>
              <div class="stat-label">Đang thuê</div>
            </div>
            <div class="stat-box">
              <div class="stat-number"><xsl:value-of select="count(//RentalContract[ActualReturnDate])"/></div>
              <div class="stat-label">Đã hoàn thành</div>
            </div>
            <div class="stat-box">
              <div class="stat-number">
                <xsl:value-of select="format-number(sum(//RentalContract/TotalPrice) div 1000000, '#,##0.0')"/>M
              </div>
              <div class="stat-label">Tổng doanh thu (VNĐ)</div>
            </div>
          </div>
          
          <xsl:choose>
            <xsl:when test="count(//RentalContract) > 0">
              <table>
                <thead>
                  <tr>
                    <th>Mã HĐ</th>
                    <th>Mã KH</th>
                    <th>Mã Xe</th>
                    <th>Ngày Thuê</th>
                    <th>Ngày Trả DK</th>
                    <th>Ngày Trả TT</th>
                    <th>Tổng Tiền</th>
                    <th>Trạng Thái</th>
                  </tr>
                </thead>
                <tbody>
                  <xsl:apply-templates select="//RentalContract">
                    <xsl:sort select="ContractID" data-type="number" order="descending"/>
                  </xsl:apply-templates>
                </tbody>
              </table>
            </xsl:when>
            <xsl:otherwise>
              <div class="no-data">
                <p>❌ Không tìm thấy hợp đồng nào!</p>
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
  
  <xsl:template match="RentalContract">
    <tr>
      <td class="contract-id">HĐ-<xsl:value-of select="ContractID"/></td>
      <td>KH-<xsl:value-of select="CustomerID"/></td>
      <td>XE-<xsl:value-of select="CarID"/></td>
      <td class="date">
        <xsl:value-of select="substring(RentDate, 9, 2)"/>/<xsl:value-of select="substring(RentDate, 6, 2)"/>/<xsl:value-of select="substring(RentDate, 1, 4)"/>
      </td>
      <td class="date">
        <xsl:value-of select="substring(ReturnDate, 9, 2)"/>/<xsl:value-of select="substring(ReturnDate, 6, 2)"/>/<xsl:value-of select="substring(ReturnDate, 1, 4)"/>
      </td>
      <td class="date">
        <xsl:choose>
          <xsl:when test="ActualReturnDate">
            <xsl:value-of select="substring(ActualReturnDate, 9, 2)"/>/<xsl:value-of select="substring(ActualReturnDate, 6, 2)"/>/<xsl:value-of select="substring(ActualReturnDate, 1, 4)"/>
          </xsl:when>
          <xsl:otherwise>
            <span class="highlight">Chưa trả</span>
          </xsl:otherwise>
        </xsl:choose>
      </td>
      <td class="price">
        <xsl:value-of select="format-number(TotalPrice, '#,###')"/> VNĐ
      </td>
      <td>
        <xsl:choose>
          <xsl:when test="ActualReturnDate">
            <span class="status-badge status-completed">✓ Hoàn thành</span>
          </xsl:when>
          <xsl:otherwise>
            <span class="status-badge status-active">⏳ Đang thuê</span>
          </xsl:otherwise>
        </xsl:choose>
      </td>
    </tr>
  </xsl:template>
  
</xsl:stylesheet>
