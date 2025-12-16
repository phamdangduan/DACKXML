<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  
  <xsl:template match="/">
    <html>
      <head>
        <meta charset="utf-8"/>
        <title>Danh sách Thanh toán</title>
        <style>
          * { margin: 0; padding: 0; box-sizing: border-box; }
          body { 
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; 
            background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);
            padding: 20px;
            min-height: 100vh;
          }
          .container { 
            max-width: 1300px; 
            margin: 0 auto; 
            background: white;
            border-radius: 15px;
            box-shadow: 0 10px 40px rgba(0,0,0,0.2);
            overflow: hidden;
          }
          .header { 
            background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);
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
            color: #38f9d7;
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
            background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);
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
            background-color: #d4f4dd;
            transform: scale(1.01);
            box-shadow: 0 2px 8px rgba(67, 233, 123, 0.3);
          }
          td { 
            padding: 15px; 
            border-bottom: 1px solid #dee2e6;
            font-size: 14px;
          }
          .payment-id {
            color: #6c757d;
            font-weight: 700;
            font-size: 15px;
          }
          .amount {
            color: #28a745;
            font-weight: bold;
            font-size: 16px;
          }
          .method-badge {
            display: inline-block;
            padding: 5px 12px;
            border-radius: 15px;
            font-size: 12px;
            font-weight: 600;
          }
          .method-cash {
            background: #d4edda;
            color: #155724;
          }
          .method-transfer {
            background: #cce5ff;
            color: #004085;
          }
          .method-card {
            background: #fff3cd;
            color: #856404;
          }
          .date {
            color: #495057;
            font-size: 13px;
          }
          .note {
            color: #6c757d;
            font-style: italic;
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
        </style>
      </head>
      <body>
        <div class="container">
          <div class="header">
            <h1>💰 DANH SÁCH THANH TOÁN</h1>
            <p>Hệ thống Quản lý Thuê Xe</p>
          </div>
          
          <div class="stats">
            <div class="stat-box">
              <div class="stat-number"><xsl:value-of select="count(//Payment)"/></div>
              <div class="stat-label">Tổng giao dịch</div>
            </div>
            <div class="stat-box">
              <div class="stat-number">
                <xsl:value-of select="format-number(sum(//Payment/Amount) div 1000000, '#,##0.0')"/>M
              </div>
              <div class="stat-label">Tổng tiền (VNĐ)</div>
            </div>
            <div class="stat-box">
              <div class="stat-number">
                <xsl:value-of select="format-number(sum(//Payment/Amount) div count(//Payment), '#,###')"/>
              </div>
              <div class="stat-label">Trung bình/giao dịch</div>
            </div>
          </div>
          
          <xsl:choose>
            <xsl:when test="count(//Payment) > 0">
              <table>
                <thead>
                  <tr>
                    <th>Mã TT</th>
                    <th>Mã HĐ</th>
                    <th>Số Tiền</th>
                    <th>Ngày Thanh Toán</th>
                    <th>Hình Thức</th>
                    <th>Ghi Chú</th>
                  </tr>
                </thead>
                <tbody>
                  <xsl:apply-templates select="//Payment">
                    <xsl:sort select="PaymentID" data-type="number" order="descending"/>
                  </xsl:apply-templates>
                </tbody>
              </table>
            </xsl:when>
            <xsl:otherwise>
              <div class="no-data">
                <p>❌ Không tìm thấy thanh toán nào!</p>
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
  
  <xsl:template match="Payment">
    <tr>
      <td class="payment-id">TT-<xsl:value-of select="PaymentID"/></td>
      <td>HĐ-<xsl:value-of select="ContractID"/></td>
      <td class="amount">
        <xsl:value-of select="format-number(Amount, '#,###')"/> VNĐ
      </td>
      <td class="date">
        <xsl:value-of select="substring(PaymentDate, 9, 2)"/>/<xsl:value-of select="substring(PaymentDate, 6, 2)"/>/<xsl:value-of select="substring(PaymentDate, 1, 4)"/>
        <xsl:text> </xsl:text>
        <xsl:value-of select="substring(PaymentDate, 12, 5)"/>
      </td>
      <td>
        <xsl:choose>
          <xsl:when test="Method='Tiền mặt' or Method='Cash'">
            <span class="method-badge method-cash">💵 Tiền mặt</span>
          </xsl:when>
          <xsl:when test="Method='Chuyển khoản' or Method='Transfer'">
            <span class="method-badge method-transfer">🏦 Chuyển khoản</span>
          </xsl:when>
          <xsl:when test="Method='Thẻ' or Method='Card'">
            <span class="method-badge method-card">💳 Thẻ</span>
          </xsl:when>
          <xsl:otherwise>
            <span class="method-badge method-cash"><xsl:value-of select="Method"/></span>
          </xsl:otherwise>
        </xsl:choose>
      </td>
      <td class="note">
        <xsl:choose>
          <xsl:when test="Note and Note != ''">
            <xsl:value-of select="Note"/>
          </xsl:when>
          <xsl:otherwise>
            <span style="color: #adb5bd;">-</span>
          </xsl:otherwise>
        </xsl:choose>
      </td>
    </tr>
  </xsl:template>
  
</xsl:stylesheet>
