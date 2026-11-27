# RecallWatch CA seed data

Source: Health Canada, Recalls and Safety Alerts open data (CFIA records).
Original: HCRSAMOpenData.csv, supplied by the project team on November 26, 2026 (Toronto).
Source download: https://recalls-rappels.canada.ca/sites/default/files/opendata-donneesouvertes/HCRSAMOpenData.csv
Licence: Open Government Licence – Canada, https://open.canada.ca/en/open-government-licence-canada

30 distinct product/brand pairs and 30 recall records were selected from the supplied file. Product names, categories, titles, issues, last-updated dates, URLs and government NIDs originate in that file. Brands are extracted from the explicit brand wording in titles. Local numeric identifiers are seed linking keys, not government identifiers or necessarily SQL identity values.

The source CSV supplies Last updated, not original publication date. The processed recalls.csv preserves this field as LastUpdated; do not represent it as verified original recall date. If the existing RecallDate property is used for this field, document and label it as the source last-updated date, or verify publication dates before importing.

The 30 retailer notices are deliberately authored fictional demonstration scenarios linked to the real recalls. Retailer names, workflow statuses and timestamps are simulated; none is evidence of an actual retailer response.

Keep the original download unchanged in SeedData/Original. Place the three processed CSVs in SeedData/Processed and this README in SeedData.
